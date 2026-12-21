using System.Globalization;
using EmailClient.Helpers;
using EmailClient.Models;
using MimeKit;

namespace EmailClient.Services;

/// <summary>
/// Chuyển đổi giữa <see cref="ComposeDraft"/> (dữ liệu trên form) và <see cref="MimeMessage"/> (thư thật).
/// </summary>
public static class MessageFactory
{
    private static readonly CultureInfo Vietnamese = new("vi-VN");

    // ---------------------------------------------------------------- Draft -> MimeMessage

    /// <exception cref="FormatException">Địa chỉ email không hợp lệ hoặc thiếu người nhận.</exception>
    /// <exception cref="IOException">Không đọc được tệp đính kèm.</exception>
    public static MimeMessage Create(MailAccount account, ComposeDraft draft)
    {
        List<MailboxAddress> to = ParseAddressList(draft.To, "Đến (To)");
        if (to.Count == 0)
        {
            throw new FormatException("Cần ít nhất một người nhận ở ô \"Đến (To)\".");
        }
        List<MailboxAddress> cc = ParseAddressList(draft.Cc, "Cc");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(draft.SenderName.Trim(), account.Email));
        message.To.AddRange(to);
        message.Cc.AddRange(cc);
        message.Subject = draft.Subject.Trim();

        if (!string.IsNullOrWhiteSpace(draft.InReplyTo))
        {
            message.InReplyTo = draft.InReplyTo;
        }
        foreach (string id in draft.References)
        {
            message.References.Add(id);
        }

        var builder = new BodyBuilder();
        if (draft.IsHtml)
        {
            builder.HtmlBody = draft.Body;
            builder.TextBody = HtmlText.ToPlainText(draft.Body); // bản text cho client không hiển thị HTML
        }
        else
        {
            builder.TextBody = draft.Body;
        }

        foreach (string path in draft.AttachmentPaths)
        {
            builder.Attachments.Add(path); // MimeKit tự đoán Content-Type theo phần mở rộng
        }

        message.Body = builder.ToMessageBody();
        return message;
    }

    /// <summary>Tách chuỗi "a@x.com, b@y.com; c@z.com" thành danh sách địa chỉ hợp lệ.</summary>
    public static List<MailboxAddress> ParseAddressList(string raw, string fieldName)
    {
        var result = new List<MailboxAddress>();
        string[] tokens = raw.Split(new[] { ',', ';' },
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (string token in tokens)
        {
            if (!MailboxAddress.TryParse(token, out MailboxAddress? mailbox) || !mailbox.Address.Contains('@'))
            {
                throw new FormatException($"Địa chỉ không hợp lệ ở ô {fieldName}: \"{token}\"");
            }
            result.Add(mailbox);
        }
        return result;
    }

    // ---------------------------------------------------------------- Trả lời / Chuyển tiếp

    public static ComposeDraft CreateReply(MimeMessage original, string ownAddress, bool replyAll)
    {
        var comparer = StringComparer.OrdinalIgnoreCase;

        // Ưu tiên Reply-To nếu người gửi có đặt, ngược lại trả lời về From.
        InternetAddressList replyTargets = original.ReplyTo.Count > 0 ? original.ReplyTo : original.From;
        List<string> to = replyTargets.Mailboxes.Select(m => m.Address).Distinct(comparer).ToList();

        List<string> cc = new();
        if (replyAll)
        {
            cc = original.To.Mailboxes
                .Concat(original.Cc.Mailboxes)
                .Select(m => m.Address)
                .Where(address => !address.Equals(ownAddress, StringComparison.OrdinalIgnoreCase))
                .Where(address => !to.Contains(address, comparer))
                .Distinct(comparer)
                .ToList();
        }

        var draft = new ComposeDraft
        {
            To = string.Join(", ", to),
            Cc = string.Join(", ", cc),
            Subject = AddSubjectPrefix(original.Subject, "Re:"),
            IsHtml = false,
            InReplyTo = original.MessageId,
            Body = "\r\n\r\n"
                 + $"Vào {original.Date.LocalDateTime.ToString("dddd, dd/MM/yyyy HH:mm", Vietnamese)}, "
                 + $"{AddressFormatter.Format(original.From)} đã viết:\r\n"
                 + Quote(GetPlainText(original)),
        };

        // References = References của thư gốc + Message-Id thư gốc (chuẩn RFC 5322 để giữ luồng hội thoại).
        draft.References.AddRange(original.References);
        if (!string.IsNullOrEmpty(original.MessageId))
        {
            draft.References.Add(original.MessageId);
        }
        return draft;
    }

    public static ComposeDraft CreateForward(MimeMessage original, IEnumerable<string> attachmentPaths)
    {
        var header =
            "---------- Thư được chuyển tiếp ----------\r\n" +
            $"Từ: {AddressFormatter.Format(original.From)}\r\n" +
            $"Ngày: {original.Date.LocalDateTime.ToString("dddd, dd/MM/yyyy HH:mm", Vietnamese)}\r\n" +
            $"Tiêu đề: {original.Subject}\r\n" +
            $"Đến: {AddressFormatter.Format(original.To)}\r\n";

        if (original.Cc.Count > 0)
        {
            header += $"Cc: {AddressFormatter.Format(original.Cc)}\r\n";
        }

        var draft = new ComposeDraft
        {
            Subject = AddSubjectPrefix(original.Subject, "Fwd:"),
            IsHtml = false,
            Body = "\r\n\r\n" + header + "\r\n" + GetPlainText(original),
        };
        draft.AttachmentPaths.AddRange(attachmentPaths);
        return draft;
    }

    // ---------------------------------------------------------------- Tiện ích

    private static string GetPlainText(MimeMessage message)
    {
        string text = message.TextBody ?? HtmlText.ToPlainText(message.HtmlBody ?? "");
        return NormalizeNewLines(text.TrimEnd());
    }

    private static string Quote(string text) =>
        string.Join("\r\n", text.Split("\r\n").Select(line => "> " + line));

    private static string NormalizeNewLines(string text) =>
        text.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");

    private static string AddSubjectPrefix(string? subject, string prefix)
    {
        subject = subject?.Trim() ?? "";
        bool alreadyPrefixed =
            subject.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
            (prefix == "Fwd:" && subject.StartsWith("Fw:", StringComparison.OrdinalIgnoreCase));

        return alreadyPrefixed ? subject : $"{prefix} {subject}";
    }
}
