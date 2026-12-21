using System.Net.Sockets;
using EmailClient.Models;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailClient.Services;

/// <summary>
/// Lớp duy nhất nói chuyện với máy chủ mail.
///  - IMAP: giữ một kết nối lâu dài tới Inbox để duyệt và đọc thư.
///  - SMTP: mở kết nối mới cho mỗi lần gửi (gửi xong đóng luôn, tránh bị server cắt do treo lâu).
/// ImapClient không an toàn đa luồng nên mọi thao tác IMAP đi qua một SemaphoreSlim.
/// </summary>
public sealed class MailService : IDisposable
{
    private const int ImapTimeoutMs = 30_000;
    private const int SmtpTimeoutMs = 120_000; // gửi tệp đính kèm lớn cần thời gian

    private readonly ImapClient _imap = new() { Timeout = ImapTimeoutMs };
    private readonly SemaphoreSlim _imapLock = new(1, 1);
    private IMailFolder? _inbox;

    public MailAccount? Account { get; private set; }
    public bool IsLoggedIn => Account is not null;

    // ---------------------------------------------------------------- Đăng nhập / đăng xuất

    /// <summary>
    /// Đăng nhập IMAP và kiểm tra luôn thông tin SMTP,
    /// để người dùng biết ngay nếu cấu hình gửi thư bị sai.
    /// </summary>
    public async Task LoginAsync(MailAccount account, CancellationToken ct = default)
    {
        await _imapLock.WaitAsync(ct);
        try
        {
            await ConnectImapAsync(account, ct);
            await VerifySmtpAsync(account, ct);
            Account = account;
        }
        catch
        {
            await DisconnectImapAsync(quit: false);
            throw;
        }
        finally
        {
            _imapLock.Release();
        }
    }

    public async Task LogoutAsync()
    {
        await _imapLock.WaitAsync();
        try
        {
            await DisconnectImapAsync(quit: true);
            Account = null;
        }
        finally
        {
            _imapLock.Release();
        }
    }

    // ---------------------------------------------------------------- Đọc thư (IMAP)

    /// <summary>
    /// Lấy một trang thư, mới nhất trước.
    /// <paramref name="endExclusive"/> = null nghĩa là lấy từ thư mới nhất;
    /// ngược lại lấy các thư có chỉ số nhỏ hơn giá trị này (thư cũ hơn).
    /// </summary>
    public Task<InboxPage> FetchPageAsync(int? endExclusive, int pageSize, CancellationToken ct = default) =>
        RunOnInboxAsync(async inbox =>
        {
            if (endExclusive is null)
            {
                // NOOP để server báo số thư hiện tại (cập nhật inbox.Count khi có thư mới).
                await _imap.NoOpAsync(ct);
            }

            int total = inbox.Count;
            int end = Math.Clamp(endExclusive ?? total, 0, total);
            int start = Math.Max(0, end - pageSize);

            if (end == 0)
            {
                return new InboxPage(Array.Empty<MailSummary>(), 0, total);
            }

            var request = new FetchRequest(
                MessageSummaryItems.UniqueId |
                MessageSummaryItems.Envelope |
                MessageSummaryItems.Flags |
                MessageSummaryItems.InternalDate);

            IList<IMessageSummary> summaries = await inbox.FetchAsync(start, end - 1, request, ct);

            var items = summaries
                .OrderByDescending(s => s.Index)
                .Select(MailSummary.FromImap)
                .ToList();

            return new InboxPage(items, start, total);
        }, ct);

    /// <summary>Tải toàn bộ nội dung một thư và đánh dấu là đã đọc.</summary>
    public Task<MimeMessage> GetMessageAsync(UniqueId uid, CancellationToken ct = default) =>
        RunOnInboxAsync(async inbox =>
        {
            MimeMessage message = await inbox.GetMessageAsync(uid, ct);
            // MailKit tải bằng BODY.PEEK[] (không tự đặt cờ \Seen) nên phải đánh dấu thủ công.
            await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true, ct);
            return message;
        }, ct);

    // ---------------------------------------------------------------- Gửi thư (SMTP)

    public async Task SendAsync(MimeMessage message, CancellationToken ct = default)
    {
        MailAccount account = Account
            ?? throw new InvalidOperationException("Bạn cần đăng nhập trước khi gửi thư.");

        using SmtpClient smtp = await ConnectSmtpAsync(account, ct);
        await smtp.SendAsync(message, ct);
        await smtp.DisconnectAsync(true, ct);
    }

    // ---------------------------------------------------------------- Nội bộ

    /// <summary>
    /// Chạy một thao tác trên Inbox. Nếu kết nối đã bị server đóng (Gmail cắt kết nối nhàn rỗi),
    /// tự kết nối lại và thử lại đúng một lần.
    /// </summary>
    private async Task<T> RunOnInboxAsync<T>(Func<IMailFolder, Task<T>> operation, CancellationToken ct)
    {
        await _imapLock.WaitAsync(ct);
        try
        {
            MailAccount account = Account
                ?? throw new InvalidOperationException("Bạn chưa đăng nhập.");

            if (!_imap.IsConnected || !_imap.IsAuthenticated || _inbox is not { IsOpen: true })
            {
                await DisconnectImapAsync(quit: false);
                await ConnectImapAsync(account, ct);
            }

            try
            {
                return await operation(_inbox!);
            }
            catch (Exception ex) when (IsConnectionLost(ex))
            {
                await DisconnectImapAsync(quit: false);
                await ConnectImapAsync(account, ct);
                return await operation(_inbox!);
            }
        }
        finally
        {
            _imapLock.Release();
        }
    }

    private async Task ConnectImapAsync(MailAccount account, CancellationToken ct)
    {
        // SecureSocketOptions.Auto: cổng 993 -> SSL ngay từ đầu; cổng 143 -> STARTTLS nếu có.
        await _imap.ConnectAsync(account.ImapHost, account.ImapPort, SecureSocketOptions.Auto, ct);
        await _imap.AuthenticateAsync(account.Email, account.AppPassword, ct);

        _inbox = _imap.Inbox;
        await _inbox.OpenAsync(FolderAccess.ReadWrite, ct); // ReadWrite để đặt được cờ "đã đọc"
    }

    private async Task DisconnectImapAsync(bool quit)
    {
        _inbox = null;
        try
        {
            if (_imap.IsConnected)
            {
                await _imap.DisconnectAsync(quit);
            }
        }
        catch
        {
            // Kết nối có thể đã chết sẵn; không có gì để làm thêm.
        }
    }

    private static async Task<SmtpClient> ConnectSmtpAsync(MailAccount account, CancellationToken ct)
    {
        var smtp = new SmtpClient { Timeout = SmtpTimeoutMs };
        try
        {
            // Auto: 465 -> SSL ngay từ đầu; 587/25 -> STARTTLS.
            await smtp.ConnectAsync(account.SmtpHost, account.SmtpPort, SecureSocketOptions.Auto, ct);
            await smtp.AuthenticateAsync(account.Email, account.AppPassword, ct);
            return smtp;
        }
        catch
        {
            smtp.Dispose();
            throw;
        }
    }

    private static async Task VerifySmtpAsync(MailAccount account, CancellationToken ct)
    {
        using SmtpClient smtp = await ConnectSmtpAsync(account, ct);
        await smtp.DisconnectAsync(true, ct);
    }

    private static bool IsConnectionLost(Exception ex) =>
        ex is IOException
           or SocketException
           or ImapProtocolException
           or ServiceNotConnectedException
           or ServiceNotAuthenticatedException
           or FolderNotOpenException;

    public void Dispose()
    {
        _imap.Dispose(); // đóng socket nếu còn mở
        _imapLock.Dispose();
    }
}
