using EmailClient.Helpers;
using EmailClient.Models;
using EmailClient.Services;
using MimeKit;

namespace EmailClient.Forms;

/// <summary>
/// Cửa sổ chính: đăng nhập / đăng xuất, cấu hình máy chủ và duyệt danh sách thư trong Inbox.
/// </summary>
public partial class MainForm : Form
{
    private readonly MailService _mail = new();
    private readonly Font _unreadFont;

    private int _oldestLoadedIndex; // chỉ số thư cũ nhất đang hiển thị, dùng cho "Tải thêm"
    private bool _busy;

    public MainForm()
    {
        InitializeComponent();
        _unreadFont = new Font(lvMails.Font, FontStyle.Bold);
        ApplySettings(SettingsStore.Load());
        SetLoggedInUi(false);
    }

    // ================================================================ Sự kiện nút

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        if (!TryReadAccount(out MailAccount? account))
        {
            return;
        }

        await RunBusyAsync("Đang đăng nhập...", async () =>
        {
            await _mail.LoginAsync(account);
            SaveSettings();
            SetLoggedInUi(true);
            await LoadFirstPageAsync();
        });
    }

    private async void btnLogout_Click(object? sender, EventArgs e)
    {
        await RunBusyAsync("Đang đăng xuất...", async () =>
        {
            CloseChildWindows();
            await _mail.LogoutAsync();
            txtPassword.Clear();
            SetLoggedInUi(false);
        });
    }

    private async void btnRefresh_Click(object? sender, EventArgs e) =>
        await RunBusyAsync("Đang làm mới hộp thư...", LoadFirstPageAsync);

    private async void btnLoadMore_Click(object? sender, EventArgs e) =>
        await RunBusyAsync("Đang tải thư cũ hơn...", LoadOlderPageAsync);

    private void btnCompose_Click(object? sender, EventArgs e) =>
        new ComposeForm(_mail, new ComposeDraft()).Show(this);

    private async void lvMails_DoubleClick(object? sender, EventArgs e) =>
        await OpenSelectedMailAsync();

    private async void lvMails_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true; // không phát tiếng "beep"
            await OpenSelectedMailAsync();
        }
    }

    /// <summary>Phím tắt: F5 làm mới, Ctrl+N soạn thư mới.</summary>
    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!_mail.IsLoggedIn || _busy)
        {
            return;
        }

        if (e.KeyCode == Keys.F5)
        {
            e.Handled = true;
            btnRefresh.PerformClick();
        }
        else if (e.Control && e.KeyCode == Keys.N)
        {
            e.Handled = true;
            btnCompose.PerformClick();
        }
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        SaveSettings();
        _mail.Dispose();
        _unreadFont.Dispose();
    }

    // ================================================================ Danh sách thư

    private async Task LoadFirstPageAsync()
    {
        InboxPage page = await _mail.FetchPageAsync(null, PageSize);

        lvMails.BeginUpdate();
        lvMails.Items.Clear();
        AddMailItems(page.Items);
        lvMails.EndUpdate();

        UpdatePaging(page);
        if (lvMails.Items.Count > 0)
        {
            lvMails.Focus();
        }
    }

    private async Task LoadOlderPageAsync()
    {
        InboxPage page = await _mail.FetchPageAsync(_oldestLoadedIndex, PageSize);

        lvMails.BeginUpdate();
        AddMailItems(page.Items);
        lvMails.EndUpdate();

        UpdatePaging(page);
    }

    private void AddMailItems(IEnumerable<MailSummary> summaries)
    {
        foreach (MailSummary summary in summaries)
        {
            var item = new ListViewItem(new[]
            {
                summary.Index.ToString(),
                summary.From,
                summary.Subject,
                summary.Date == DateTimeOffset.MinValue ? "" : summary.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss"),
            })
            {
                Tag = summary,
            };

            if (!summary.IsRead)
            {
                item.Font = _unreadFont; // thư chưa đọc in đậm
            }
            lvMails.Items.Add(item);
        }
    }

    private void UpdatePaging(InboxPage page)
    {
        _oldestLoadedIndex = page.StartIndex;
        btnLoadMore.Visible = _oldestLoadedIndex > 0;
        lblStatus.Text = page.TotalCount == 0
            ? "Hộp thư đến trống."
            : $"Hộp thư đến: đang hiển thị {lvMails.Items.Count}/{page.TotalCount} thư (mới nhất ở trên). Nhấp đúp để đọc.";
    }

    private async Task OpenSelectedMailAsync()
    {
        if (lvMails.SelectedItems.Count == 0)
        {
            return;
        }

        ListViewItem item = lvMails.SelectedItems[0];
        if (item.Tag is not MailSummary summary)
        {
            return;
        }

        await RunBusyAsync("Đang tải nội dung thư...", async () =>
        {
            MimeMessage message = await _mail.GetMessageAsync(summary.Uid);

            item.Font = lvMails.Font; // đã đọc -> bỏ in đậm
            item.Tag = summary with { IsRead = true };
            lblStatus.Text = $"Đã mở: {summary.Subject}";

            new ReadMailForm(_mail, message).Show(this);
        });
    }

    // ================================================================ Trạng thái giao diện

    private void SetLoggedInUi(bool loggedIn)
    {
        txtEmail.Enabled = !loggedIn;
        txtPassword.Enabled = !loggedIn;
        grpSettings.Enabled = !loggedIn;

        btnLogin.Visible = !loggedIn;
        btnCompose.Visible = loggedIn;
        btnRefresh.Visible = loggedIn;
        btnLogout.Visible = loggedIn;

        // Khi đã đăng nhập, phím Enter dùng để mở thư thay vì bấm "Đăng nhập".
        AcceptButton = loggedIn ? null : btnLogin;
        Text = loggedIn ? $"Email Client — {_mail.Account?.Email}" : "Email Client";

        if (!loggedIn)
        {
            lvMails.Items.Clear();
            btnLoadMore.Visible = false;
            lblStatus.Text = "Chưa đăng nhập.";
            txtPassword.Focus();
        }
    }

    /// <summary>
    /// Chạy một thao tác mạng: khoá giao diện, hiện con trỏ chờ, bắt lỗi và hiện thông báo dễ hiểu.
    /// </summary>
    private async Task RunBusyAsync(string status, Func<Task> action)
    {
        if (_busy)
        {
            return;
        }

        _busy = true;
        UseWaitCursor = true;
        grpLogin.Enabled = false;
        grpSettings.Enabled = false;
        btnLoadMore.Enabled = false;
        lblStatus.Text = status;

        try
        {
            await action();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Thao tác thất bại.";
            MessageBox.Show(this, ErrorMessages.Describe(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _busy = false;
            UseWaitCursor = false;
            grpLogin.Enabled = true;
            grpSettings.Enabled = !_mail.IsLoggedIn;
            btnLoadMore.Enabled = true;
        }
    }

    private void CloseChildWindows()
    {
        foreach (Form child in OwnedForms)
        {
            child.Close();
        }
    }

    // ================================================================ Đọc dữ liệu nhập & cài đặt

    private int PageSize => (int)nudPageSize.Value;

    private bool TryReadAccount([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out MailAccount? account)
    {
        account = null;
        string email = txtEmail.Text.Trim();
        // App Password của Google thường hiển thị dạng "abcd efgh ijkl mnop" -> bỏ khoảng trắng.
        string password = txtPassword.Text.Replace(" ", "");

        if (!MailboxAddress.TryParse(email, out _) || !email.Contains('@'))
        {
            ShowWarning("Tài khoản phải là một địa chỉ email hợp lệ.", txtEmail);
            return false;
        }
        if (password.Length == 0)
        {
            ShowWarning("Hãy nhập App Password.", txtPassword);
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtImapHost.Text) || string.IsNullOrWhiteSpace(txtSmtpHost.Text))
        {
            ShowWarning("Hãy nhập địa chỉ máy chủ IMAP và SMTP.", txtImapHost);
            return false;
        }

        account = new MailAccount(
            email, password,
            txtImapHost.Text.Trim(), (int)nudImapPort.Value,
            txtSmtpHost.Text.Trim(), (int)nudSmtpPort.Value);
        return true;
    }

    private void ShowWarning(string message, Control focusTarget)
    {
        MessageBox.Show(this, message, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focusTarget.Focus();
    }

    private void ApplySettings(AppSettings settings)
    {
        txtEmail.Text = settings.Email;
        txtImapHost.Text = settings.ImapHost;
        txtSmtpHost.Text = settings.SmtpHost;
        nudImapPort.Value = Clamp(settings.ImapPort, nudImapPort);
        nudSmtpPort.Value = Clamp(settings.SmtpPort, nudSmtpPort);
        nudPageSize.Value = Clamp(settings.PageSize, nudPageSize);
    }

    private void SaveSettings()
    {
        // Đọc lại từ đĩa để không ghi đè các giá trị do form khác lưu (vd. tên hiển thị khi gửi thư).
        AppSettings settings = SettingsStore.Load();
        settings.Email = txtEmail.Text.Trim();
        settings.ImapHost = txtImapHost.Text.Trim();
        settings.ImapPort = (int)nudImapPort.Value;
        settings.SmtpHost = txtSmtpHost.Text.Trim();
        settings.SmtpPort = (int)nudSmtpPort.Value;
        settings.PageSize = PageSize;
        SettingsStore.Save(settings);
    }

    private static decimal Clamp(int value, NumericUpDown box) =>
        Math.Clamp(value, box.Minimum, box.Maximum);
}
