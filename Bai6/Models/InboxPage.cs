namespace EmailClient.Models;

/// <summary>
/// Một "trang" thư lấy từ Inbox.
/// <paramref name="StartIndex"/> là chỉ số (0-based, tính từ thư cũ nhất) của thư cũ nhất trong trang;
/// dùng làm mốc để tải tiếp các thư cũ hơn.
/// </summary>
public sealed record InboxPage(IReadOnlyList<MailSummary> Items, int StartIndex, int TotalCount);
