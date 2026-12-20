using System.Net.Sockets;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace Bai1;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        var from = txtFrom.Text.Trim();
        var appPassword = txtPassword.Text.Replace(" ", "");
        var toList = MailSender.SplitAddresses(txtTo.Text);
        var subject = txtSubject.Text.Trim();
        var body = txtBody.Text;

        var inputError = ValidateInput(from, appPassword, toList, subject);
        if (inputError is not null)
        {
            MessageBox.Show(inputError, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetBusy(true);
        try
        {
            var message = MailSender.BuildMessage(from, toList, subject, body);
            await MailSender.SendAsync(message, from, appPassword);
            MessageBox.Show($"Đã gửi email tới: {string.Join(", ", toList)}", "Gửi thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SslHandshakeException)
        {
            MessageBox.Show("Không thiết lập được kết nối SSL/TLS an toàn tới server.", "Lỗi kết nối",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (AuthenticationException)
        {
            MessageBox.Show("Xác thực thất bại. Hãy kiểm tra địa chỉ Gmail và dùng App Password (16 ký tự), không dùng mật khẩu thường.",
                "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (SmtpCommandException ex)
        {
            MessageBox.Show($"Server từ chối yêu cầu: {ex.Message}", "Lỗi gửi mail",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (SmtpProtocolException)
        {
            MessageBox.Show("Lỗi giao thức SMTP, vui lòng thử lại.", "Lỗi gửi mail",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (SocketException)
        {
            MessageBox.Show($"Không kết nối được tới {MailSender.SmtpHost}:{MailSender.SmtpPort}. Kiểm tra kết nối mạng.",
                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (IOException)
        {
            MessageBox.Show("Mất kết nối tới server trong khi gửi.", "Lỗi kết nối",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private static string? ValidateInput(string from, string appPassword, List<string> toList, string subject)
    {
        if (!MailSender.IsValidAddress(from)) return "Địa chỉ From không hợp lệ.";
        if (string.IsNullOrEmpty(appPassword)) return "Chưa nhập App Password.";
        if (toList.Count == 0) return "Chưa nhập người nhận (To).";

        var invalid = toList.Where(address => !MailSender.IsValidAddress(address)).ToList();
        if (invalid.Count > 0) return "Địa chỉ người nhận không hợp lệ: " + string.Join(", ", invalid);

        if (string.IsNullOrEmpty(subject)) return "Chưa nhập Subject.";
        return null;
    }

    private void SetBusy(bool busy)
    {
        btnSend.Enabled = !busy;
        btnSend.Text = busy ? "Đang gửi..." : "SEND";
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }
}
