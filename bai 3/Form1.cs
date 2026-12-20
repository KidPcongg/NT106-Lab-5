using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using MailKit.Security;
using MimeKit;

namespace Bai3;

public partial class Form1 : Form
{
    private const string PopHost = "pop.gmail.com";
    private const int PopPort = 995;
    private const string ImapHost = "imap.gmail.com";
    private const int ImapPort = 993;
    private const int MaxEmailsToLoad = 20;

    private sealed record EmailRow(string Subject, string From, string DateText);
    private sealed record FetchResult(int Total, string RecentText, List<EmailRow> Rows);

    public Form1()
    {
        InitializeComponent();
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        var email = txtEmail.Text.Trim();
        var password = txtPassword.Text.Trim();
        var usePop = rdoPOP.Checked;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show(
                "Vui lòng nhập đầy đủ Email và Password (App Password đối với Gmail).",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        SetBusy(true);
        try
        {
            var result = await Task.Run(() =>
                usePop ? FetchPop(email, password) : FetchImap(email, password));

            lblTotal.Text = result.Total.ToString();
            lblRecent.Text = result.RecentText;

            lvEmails.BeginUpdate();
            lvEmails.Items.Clear();
            foreach (var row in result.Rows)
            {
                var item = new ListViewItem(row.Subject);
                item.SubItems.Add(row.From);
                item.SubItems.Add(row.DateText);
                lvEmails.Items.Add(item);
            }
            lvEmails.EndUpdate();

            if (usePop && result.Total == 0)
            {
                MessageBox.Show(
                    "Đăng nhập thành công nhưng không có email nào.\nVới Gmail POP3, hãy bật POP trong phần Cài đặt > Chuyển tiếp và POP/IMAP của Gmail.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (AuthenticationException)
        {
            MessageBox.Show(
                "Xác thực thất bại. Nếu dùng Gmail, hãy kiểm tra lại địa chỉ email và dùng App Password (16 ký tự) thay cho mật khẩu thường.",
                "Lỗi đăng nhập",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể đọc mail: {ex.Message}",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        btnLogin.Enabled = !busy;
        rdoPOP.Enabled = !busy;
        rdoIMAP.Enabled = !busy;
        btnLogin.Text = busy ? "Đang tải..." : "LOGIN";
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private static FetchResult FetchPop(string email, string password)
    {
        using var client = new Pop3Client();
        client.Connect(PopHost, PopPort, true);
        client.Authenticate(email, password);

        int total = client.Count;
        int stop = Math.Max(0, total - MaxEmailsToLoad);
        var rows = new List<EmailRow>(Math.Min(total, MaxEmailsToLoad));
        for (int i = total - 1; i >= stop; i--)
        {
            rows.Add(ToRow(client.GetMessage(i)));
        }

        client.Disconnect(true);
        // POP3 does not report a Recent count like IMAP does.
        return new FetchResult(total, "N/A", rows);
    }

    private static FetchResult FetchImap(string email, string password)
    {
        using var client = new ImapClient();
        client.Connect(ImapHost, ImapPort, true);
        client.Authenticate(email, password);

        var inbox = client.Inbox;
        inbox.Open(FolderAccess.ReadOnly);

        int total = inbox.Count;
        int recent = inbox.Recent;
        int stop = Math.Max(0, total - MaxEmailsToLoad);
        var rows = new List<EmailRow>(Math.Min(total, MaxEmailsToLoad));
        for (int i = total - 1; i >= stop; i--)
        {
            rows.Add(ToRow(inbox.GetMessage(i)));
        }

        client.Disconnect(true);
        return new FetchResult(total, recent.ToString(), rows);
    }

    private static EmailRow ToRow(MimeMessage message)
    {
        var subject = string.IsNullOrWhiteSpace(message.Subject) ? "(Không có tiêu đề)" : message.Subject;
        var from = message.From.ToString();
        var date = message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss");
        return new EmailRow(subject, from, date);
    }
}
