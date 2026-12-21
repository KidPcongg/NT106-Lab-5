using EmailClient.Helpers;
using MailKit;

namespace EmailClient.Models;

/// <summary>Thông tin rút gọn của một thư, dùng để hiển thị trên danh sách.</summary>
public sealed record MailSummary(
    UniqueId Uid,
    int Index,
    string From,
    string Subject,
    DateTimeOffset Date,
    bool IsRead)
{
    public static MailSummary FromImap(IMessageSummary summary)
    {
        var envelope = summary.Envelope;

        string from = envelope?.From is { Count: > 0 } senders
            ? AddressFormatter.Format(senders)
            : "(không rõ người gửi)";

        string subject = string.IsNullOrWhiteSpace(envelope?.Subject)
            ? "(Không có tiêu đề)"
            : envelope!.Subject;

        DateTimeOffset date = envelope?.Date ?? summary.InternalDate ?? DateTimeOffset.MinValue;
        bool isRead = summary.Flags?.HasFlag(MessageFlags.Seen) ?? false;

        return new MailSummary(summary.UniqueId, summary.Index, from, subject, date, isRead);
    }
}
