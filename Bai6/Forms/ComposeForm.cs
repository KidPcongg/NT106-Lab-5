using EmailClient.Helpers;
using EmailClient.Models;
using EmailClient.Services;
using MimeKit;

namespace EmailClient.Forms;

/// <summary>
/// Soạn và gửi thư: thư mới, trả lời hoặc chuyển tiếp (tuỳ <see cref="ComposeDraft"/> truyền vào).
/// Hỗ trợ nội dung text/HTML và nhiều tệp đính kèm (chọn bằng hộp thoại hoặc kéo-thả).
/// </summary>
public partial class ComposeForm : Form
{
    /// <summary>
    /// Gmail giới hạn 25 MB cho cả thư sau khi mã hoá base64 (tăng ~33%),
    /// nên tổng dung lượng tệp gốc nên dưới khoảng 18 MB.
    /// </summary>
    private const long MaxRawAttachmentBytes = 18L * 1024 * 1024;

    private readonly MailService _mail;
    private readonly ComposeDraft _draft;

    public ComposeForm(MailService mail, ComposeDraft draft)
    {
        InitializeComponent();
        _mail = mail;
        _draft = draft;

        txtFrom.Text = mail.Account?.Email ?? "";
        txtName.Text = string.IsNullOrWhiteSpace(draft.SenderName)
            ? SettingsStore.Load().DisplayName
            : draft.SenderName;
        txtTo.Text = draft.To;
        txtCc.Text = draft.Cc;
        txtSubject.Text = draft.Subject;
        chkHtml.Checked = draft.IsHtml;
        txtBody.Text = draft.Body;

        foreach (string path in draft.AttachmentPaths)
        {
            AddAttachment(path);
        }
        UpdateAttachmentInfo();

        Text = string.IsNullOrWhiteSpace(draft.Subject) ? "Soạn thư mới" : draft.Subject;
    }

    private void ComposeForm_Shown(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTo.Text))
        {
            txtTo.Focus(); // thư mới / chuyển tiếp: nhập người nhận trước
        }
        else
        {
            txtBody.Focus(); // trả lời: con trỏ ở đầu nội dung, phía trên phần trích dẫn
            txtBody.SelectionStart = 0;
            txtBody.SelectionLength = 0;
        }
    }

    /// <summary>Ctrl+Enter để gửi nhanh.</summary>
    private void ComposeForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter && btnSend.Enabled)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            btnSend.PerformClick();
        }
    }

    // ================================================================ Gửi thư

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        if (_mail.Account is not { } account)
        {
            ShowWarning("Bạn đã đăng xuất. Hãy đăng nhập lại để gửi thư.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtSubject.Text) &&
            MessageBox.Show(this, "Thư chưa có tiêu đề. Vẫn gửi?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        if (TotalAttachmentBytes() > MaxRawAttachmentBytes)
        {
            ShowWarning($"Tổng dung lượng tệp đính kèm vượt {FileSize.Format(MaxRawAttachmentBytes)}.\n" +
                        "Gmail giới hạn 25 MB mỗi thư (sau mã hoá). Hãy gỡ bớt tệp hoặc chia sẻ qua Google Drive.");
            return;
        }

        MimeMessage message;
        try
        {
            message = MessageFactory.Create(account, BuildDraft());
        }
        catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
        {
            ShowWarning(ex.Message);
            return;
        }

        SetSending(true);
        try
        {
            await _mail.SendAsync(message);
            RememberSenderName();
            MessageBox.Show(this, "Đã gửi thư thành công.", "Gửi thư", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ErrorMessages.Describe(ex), "Gửi thư thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                SetSending(false);
            }
        }
    }

    /// <summary>Gom dữ liệu trên form thành bản nháp; giữ lại thông tin hội thoại của thư gốc khi trả lời.</summary>
    private ComposeDraft BuildDraft()
    {
        var draft = new ComposeDraft
        {
            SenderName = txtName.Text,
            To = txtTo.Text,
            Cc = txtCc.Text,
            Subject = txtSubject.Text,
            Body = txtBody.Text,
            IsHtml = chkHtml.Checked,
            InReplyTo = _draft.InReplyTo,
        };
        draft.References.AddRange(_draft.References);
        draft.AttachmentPaths.AddRange(AttachmentItems.Select(item => item.Path));
        return draft;
    }

    private void SetSending(bool sending)
    {
        UseWaitCursor = sending;
        foreach (Control control in Controls)
        {
            control.Enabled = !sending;
        }
        btnSend.Text = sending ? "Đang gửi..." : "Gửi";
    }

    private void RememberSenderName()
    {
        AppSettings settings = SettingsStore.Load();
        settings.DisplayName = txtName.Text.Trim();
        SettingsStore.Save(settings);
    }

    private void ShowWarning(string message) =>
        MessageBox.Show(this, message, "Không thể gửi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    // ================================================================ Tệp đính kèm

    private void btnAddAttachment_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Multiselect = true,
            Title = "Chọn tệp đính kèm",
            Filter = "Tất cả tệp (*.*)|*.*",
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foreach (string path in dialog.FileNames)
        {
            AddAttachment(path);
        }
        UpdateAttachmentInfo();
    }

    private void btnRemoveAttachment_Click(object? sender, EventArgs e) => RemoveSelectedAttachments();

    private void lstAttachments_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete)
        {
            RemoveSelectedAttachments();
        }
    }

    private void lstAttachments_DragEnter(object? sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private void lstAttachments_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] paths)
        {
            foreach (string path in paths)
            {
                AddAttachment(path);
            }
            UpdateAttachmentInfo();
        }
    }

    private void AddAttachment(string path)
    {
        if (!File.Exists(path))
        {
            return; // bỏ qua thư mục hoặc tệp không còn tồn tại
        }

        bool alreadyAdded = AttachmentItems.Any(item =>
            string.Equals(item.Path, path, StringComparison.OrdinalIgnoreCase));
        if (!alreadyAdded)
        {
            lstAttachments.Items.Add(new AttachmentItem(path, new FileInfo(path).Length));
        }
    }

    private void RemoveSelectedAttachments()
    {
        foreach (AttachmentItem item in lstAttachments.SelectedItems.Cast<AttachmentItem>().ToList())
        {
            lstAttachments.Items.Remove(item);
        }
        UpdateAttachmentInfo();
    }

    private void UpdateAttachmentInfo()
    {
        int count = lstAttachments.Items.Count;
        long total = TotalAttachmentBytes();

        lblAttachmentInfo.Text = count == 0
            ? "Chưa có tệp đính kèm (có thể kéo-thả tệp vào ô bên trên)"
            : $"{count} tệp — tổng {FileSize.Format(total)}";
        lblAttachmentInfo.ForeColor = total > MaxRawAttachmentBytes ? Color.Firebrick : SystemColors.GrayText;
    }

    private IEnumerable<AttachmentItem> AttachmentItems => lstAttachments.Items.Cast<AttachmentItem>();

    private long TotalAttachmentBytes() => AttachmentItems.Sum(item => item.Size);

    /// <summary>Một dòng trong danh sách đính kèm: hiển thị "tên (dung lượng)", giữ đường dẫn đầy đủ.</summary>
    private sealed record AttachmentItem(string Path, long Size)
    {
        public override string ToString() => $"{System.IO.Path.GetFileName(Path)}  ({FileSize.Format(Size)})";
    }
}
