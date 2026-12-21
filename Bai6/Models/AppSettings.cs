namespace EmailClient.Models;

/// <summary>Cài đặt được ghi nhớ giữa các lần chạy. KHÔNG chứa mật khẩu.</summary>
public sealed class AppSettings
{
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string ImapHost { get; set; } = "imap.gmail.com";
    public int ImapPort { get; set; } = 993;
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int SmtpPort { get; set; } = 465;
    public int PageSize { get; set; } = 30;
}
