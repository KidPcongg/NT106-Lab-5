namespace EmailClient.Models;

/// <summary>
/// Thông tin đăng nhập và máy chủ của một tài khoản mail.
/// Chỉ giữ trong bộ nhớ khi đang đăng nhập, không bao giờ ghi ra đĩa.
/// </summary>
public sealed class MailAccount
{
    public MailAccount(string email, string appPassword,
                       string imapHost, int imapPort,
                       string smtpHost, int smtpPort)
    {
        Email = email;
        AppPassword = appPassword;
        ImapHost = imapHost;
        ImapPort = imapPort;
        SmtpHost = smtpHost;
        SmtpPort = smtpPort;
    }

    public string Email { get; }
    public string AppPassword { get; }
    public string ImapHost { get; }
    public int ImapPort { get; }
    public string SmtpHost { get; }
    public int SmtpPort { get; }

    // Không in mật khẩu ra log/debugger.
    public override string ToString() => Email;
}
