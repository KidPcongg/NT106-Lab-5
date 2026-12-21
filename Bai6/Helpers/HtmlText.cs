using System.Net;
using System.Text.RegularExpressions;

namespace EmailClient.Helpers;

/// <summary>Chuyển HTML thành văn bản thuần (dùng khi trích dẫn thư gốc lúc trả lời/chuyển tiếp).</summary>
public static class HtmlText
{
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.Singleline;

    public static string ToPlainText(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return "";
        }

        string text = Regex.Replace(html, @"<(script|style|head|title)[^>]*>.*?</\1\s*>", "", Options);
        text = Regex.Replace(text, @"<br\s*/?>", "\n", Options);
        text = Regex.Replace(text, @"</(p|div|tr|li|h[1-6]|table|blockquote)\s*>", "\n", Options);
        text = Regex.Replace(text, @"<[^>]+>", "", Options);
        text = WebUtility.HtmlDecode(text);
        text = Regex.Replace(text, @"[ \t\u00A0]+", " ");
        text = Regex.Replace(text, @" ?\n ?", "\n");
        text = Regex.Replace(text, @"\n{3,}", "\n\n");
        return text.Trim();
    }
}
