using MimeKit;

namespace EmailClient.Helpers;

/// <summary>Định dạng địa chỉ để hiển thị: "Tên" &lt;email&gt; hoặc chỉ email.</summary>
public static class AddressFormatter
{
    public static string Format(MailboxAddress mailbox) =>
        string.IsNullOrWhiteSpace(mailbox.Name)
            ? mailbox.Address
            : $"\"{mailbox.Name}\" <{mailbox.Address}>";

    public static string Format(InternetAddressList list) =>
        string.Join(", ", list.Mailboxes.Select(m => Format(m)));
}
