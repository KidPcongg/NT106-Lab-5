using System.Net;
using System.Text.RegularExpressions;
using MimeKit;

namespace EmailClient.Helpers;

/// <summary>Tạo trang HTML để hiển thị nội dung một thư trong WebView2.</summary>
public static class MailHtmlRenderer
{
    private const string TextPageStyle =
        "<meta charset=\"utf-8\">" +
        "<style>body{font-family:'Segoe UI',Arial,sans-serif;font-size:14px;margin:16px;color:#222}" +
        ".plain{white-space:pre-wrap;word-wrap:break-word}</style>";

    public static string Render(MimeMessage message)
    {
        if (message.HtmlBody is { } html)
        {
            return InlineEmbeddedImages(html, message);
        }

        if (message.TextBody is { } text)
        {
            return TextPageStyle + "<div class=\"plain\">" + Linkify(WebUtility.HtmlEncode(text)) + "</div>";
        }

        return TextPageStyle + "<p style=\"color:#888\"><i>(Thư không có nội dung)</i></p>";
    }

    /// <summary>
    /// Ảnh nhúng trong thư được tham chiếu bằng "cid:&lt;Content-ID&gt;".
    /// Trình duyệt không hiểu "cid:" nên đổi sang data URI (base64) lấy từ phần MIME tương ứng.
    /// </summary>
    private static string InlineEmbeddedImages(string html, MimeMessage message)
    {
        foreach (MimePart part in message.BodyParts.OfType<MimePart>())
        {
            if (string.IsNullOrEmpty(part.ContentId) || part.Content is null)
            {
                continue;
            }

            using var buffer = new MemoryStream();
            part.Content.DecodeTo(buffer);
            string dataUri = $"data:{part.ContentType.MimeType};base64,{Convert.ToBase64String(buffer.ToArray())}";

            html = Regex.Replace(html, "cid:" + Regex.Escape(part.ContentId), _ => dataUri, RegexOptions.IgnoreCase);
        }
        return html;
    }

    private static string Linkify(string encodedText) =>
        Regex.Replace(encodedText, @"https?://[^\s<]+", match => $"<a href=\"{match.Value}\">{match.Value}</a>");
}
