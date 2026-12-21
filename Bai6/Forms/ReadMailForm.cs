using System.Diagnostics;
using System.Globalization;
using EmailClient.Helpers;
using EmailClient.Models;
using EmailClient.Services;
using Microsoft.Web.WebView2.Core;
using MimeKit;

namespace EmailClient.Forms;

/// <summary>
/// Hiển thị một thư: phần đầu (Từ/Đến/Ngày/Cc/Tiêu đề), nội dung HTML qua WebView2,
/// danh sách tệp đính kèm, và các nút Trả lời / Trả lời tất cả / Chuyển tiếp.
/// </summary>
public partial class ReadMailForm : Form
{
    private const int HeaderLineHeight = 22;

    private readonly MailService _mail;
    private readonly MimeMessage _message;
    private readonly List<MimeEntity> _attachments;

    private string? _bodyFilePath; // tệp HTML tạm chứa nội dung thư
    private string? _bodyUri;

    public ReadMailForm(MailService mail, MimeMessage message)
    {
        InitializeComponent();
        _mail = mail;
        _message = message;
        _attachments = message.Attachments.ToList();

        FillHeader();
        FillAttachments();
    }

    // ================================================================ Phần đầu thư & đính kèm

    private void FillHeader()
    {
        string subject = string.IsNullOrWhiteSpace(_message.Subject) ? "(Không có tiêu đề)" : _message.Subject;
        Text = subject;
        lblSubject.Text = subject;
        lblFrom.Text = AddressFormatter.Format(_message.From);
        lblTo.Text = AddressFormatter.Format(_message.To);
        lblDate.Text = _message.Date.LocalDateTime.ToString("dddd, dd/MM/yyyy HH:mm", new CultureInfo("vi-VN"));

        if (_message.Cc.Count > 0)
        {
            lblCc.Text = AddressFormatter.Format(_message.Cc);
        }
        else
        {
            // Không có Cc: ẩn dòng Cc và kéo tiêu đề lên.
            lblCc.Visible = false;
            lblCcCaption.Visible = false;
            lblSubject.Top -= HeaderLineHeight;
            pnlHeader.Height -= HeaderLineHeight;
        }
    }

    private void FillAttachments()
    {
        if (_attachments.Count == 0)
        {
            pnlAttachments.Visible = false;
            return;
        }

        lblAttachments.Text = $"Tệp đính kèm ({_attachments.Count}) — nhấp đúp để lưu";
        foreach (MimeEntity attachment in _attachments)
        {
            lstAttachments.Items.Add(AttachmentHelper.GetFileName(attachment));
        }
        lstAttachments.SelectedIndex = 0;
    }

    // ================================================================ Nội dung HTML (WebView2)

    private async void ReadMailForm_Load(object? sender, EventArgs e)
    {
        try
        {
            CoreWebView2Environment environment = await WebViewEnvironment.GetAsync();
            await webBody.EnsureCoreWebView2Async(environment);

            CoreWebView2 core = webBody.CoreWebView2;
            // Thư có thể chứa mã độc: tắt JavaScript, chỉ hiển thị.
            core.Settings.IsScriptEnabled = false;
            core.Settings.IsWebMessageEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.NavigationStarting += CoreWebView2_NavigationStarting;
            core.NewWindowRequested += CoreWebView2_NewWindowRequested;

            // Ghi ra tệp tạm rồi mở (NavigateToString giới hạn 2 MB, thư có ảnh nhúng dễ vượt).
            _bodyFilePath = TempFiles.WriteHtml(MailHtmlRenderer.Render(_message));
            _bodyUri = new Uri(_bodyFilePath).AbsoluteUri;
            core.Navigate(_bodyUri);
        }
        catch (WebView2RuntimeNotFoundException)
        {
            ShowPlainTextFallback("[Máy chưa cài Microsoft Edge WebView2 Runtime nên thư được hiển thị dạng văn bản thuần.]");
        }
        catch (ObjectDisposedException)
        {
            // Người dùng đóng cửa sổ trước khi WebView2 khởi tạo xong.
        }
        catch (Exception ex)
        {
            ShowPlainTextFallback($"[Không hiển thị được HTML: {ex.Message}]");
        }
    }

    /// <summary>Chỉ cho phép hiển thị chính trang thư; mọi liên kết mở bằng trình duyệt mặc định.</summary>
    private void CoreWebView2_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        bool isMailPage = _bodyUri is not null &&
                          (e.Uri == _bodyUri || e.Uri.StartsWith(_bodyUri + "#", StringComparison.Ordinal));
        if (isMailPage)
        {
            return;
        }

        e.Cancel = true;
        OpenInDefaultBrowser(e.Uri);
    }

    private void CoreWebView2_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
    {
        e.Handled = true;
        OpenInDefaultBrowser(e.Uri);
    }

    private static void OpenInDefaultBrowser(string uri)
    {
        if (!Uri.TryCreate(uri, UriKind.Absolute, out Uri? parsed) ||
            parsed.Scheme is not ("http" or "https" or "mailto"))
        {
            return; // không mở các scheme lạ (file:, javascript:, ...)
        }
        Process.Start(new ProcessStartInfo(parsed.AbsoluteUri) { UseShellExecute = true });
    }

    private void ShowPlainTextFallback(string notice)
    {
        if (IsDisposed)
        {
            return;
        }

        string text = _message.TextBody ?? HtmlText.ToPlainText(_message.HtmlBody ?? "");
        txtFallback.Text = notice + "\r\n\r\n" + text.Replace("\r\n", "\n").Replace("\n", "\r\n");
        webBody.Visible = false;
        txtFallback.Visible = true;
    }

    // ================================================================ Lưu tệp đính kèm

    private void lstAttachments_DoubleClick(object? sender, EventArgs e) => SaveSelectedAttachment();

    private void btnSaveAttachment_Click(object? sender, EventArgs e) => SaveSelectedAttachment();

    private void SaveSelectedAttachment()
    {
        int index = lstAttachments.SelectedIndex;
        if (index < 0)
        {
            return;
        }

        MimeEntity attachment = _attachments[index];
        string fileName = AttachmentHelper.GetFileName(attachment);

        using var dialog = new SaveFileDialog
        {
            FileName = fileName,
            Filter = "Tất cả tệp (*.*)|*.*",
            Title = "Lưu tệp đính kèm",
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            AttachmentHelper.SaveTo(attachment, dialog.FileName);
            MessageBox.Show(this, $"Đã lưu: {dialog.FileName}", "Lưu tệp", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Không lưu được tệp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSaveAll_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog { Description = "Chọn thư mục lưu tất cả tệp đính kèm" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            List<string> saved = AttachmentHelper.SaveAll(_attachments, dialog.SelectedPath);
            MessageBox.Show(this, $"Đã lưu {saved.Count} tệp vào {dialog.SelectedPath}", "Lưu tệp",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Không lưu được tệp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ================================================================ Trả lời / Chuyển tiếp

    private void btnReply_Click(object? sender, EventArgs e) =>
        OpenCompose(MessageFactory.CreateReply(_message, OwnAddress, replyAll: false));

    private void btnReplyAll_Click(object? sender, EventArgs e) =>
        OpenCompose(MessageFactory.CreateReply(_message, OwnAddress, replyAll: true));

    private void btnForward_Click(object? sender, EventArgs e)
    {
        List<string> attachmentPaths;
        try
        {
            // Tệp đính kèm của thư gốc được lưu tạm rồi đính kèm lại vào thư chuyển tiếp.
            attachmentPaths = AttachmentHelper.ExtractToTempFolder(_attachments);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Không chuẩn bị được tệp đính kèm: {ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        OpenCompose(MessageFactory.CreateForward(_message, attachmentPaths));
    }

    private string OwnAddress => _mail.Account?.Email ?? "";

    private void OpenCompose(ComposeDraft draft)
    {
        if (!_mail.IsLoggedIn)
        {
            MessageBox.Show(this, "Bạn đã đăng xuất. Hãy đăng nhập lại để gửi thư.", "Chưa đăng nhập",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Cửa sổ soạn thư thuộc về MainForm để khi đăng xuất sẽ được đóng cùng.
        new ComposeForm(_mail, draft).Show(Owner ?? this);
    }

    private void ReadMailForm_FormClosed(object? sender, FormClosedEventArgs e) =>
        TempFiles.TryDelete(_bodyFilePath);
}
