using System.Text.RegularExpressions;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Bai1;

/// <summary>
/// Gửi email qua SMTP của Gmail bằng MailKit.
/// Tách riêng khỏi giao diện để có thể kiểm thử bằng ứng dụng console.
/// </summary>
public static class MailSender
{
    public const string SmtpHost = "smtp.gmail.com";
    public const int SmtpPort = 465; // SSL ngay khi kết nối (theo bảng cấu hình trong đề)

    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public static bool IsValidAddress(string address) => EmailPattern.IsMatch(address);

    /// <summary>Tách danh sách người nhận, phân cách bằng dấu phẩy hoặc chấm phẩy.</summary>
    public static List<string> SplitAddresses(string text) =>
        text.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

    public static MimeMessage BuildMessage(string from, IEnumerable<string> toList, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        foreach (var to in toList)
        {
            message.To.Add(MailboxAddress.Parse(to));
        }
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body }; // MimeKit tự chọn UTF-8 khi có tiếng Việt
        return message;
    }

    /// <summary>Kết nối SSL, đăng nhập bằng App Password rồi gửi thư.</summary>
    public static async Task SendAsync(MimeMessage message, string username, string appPassword,
        CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient();
        // Trên macOS, bước kiểm tra thu hồi chứng chỉ (OCSP/CRL) có thể không hoàn tất khiến MailKit từ chối kết nối.
        // Chuỗi chứng chỉ và tên máy chủ vẫn được kiểm tra; chỉ bỏ bước kiểm tra thu hồi.
        client.CheckCertificateRevocation = false;
        await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.SslOnConnect, cancellationToken);
        await client.AuthenticateAsync(username, appPassword, cancellationToken);
        await client.SendAsync(message, cancellationToken); // extension method trong namespace MailKit (MailKit 5)
        await client.DisconnectAsync(true, cancellationToken);
    }
}
