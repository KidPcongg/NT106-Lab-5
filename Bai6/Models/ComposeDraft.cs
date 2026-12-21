namespace EmailClient.Models;

/// <summary>Dữ liệu một thư đang soạn (thư mới, trả lời hoặc chuyển tiếp).</summary>
public sealed class ComposeDraft
{
    public string SenderName { get; set; } = "";
    public string To { get; set; } = "";
    public string Cc { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public bool IsHtml { get; set; }

    /// <summary>Message-Id của thư gốc khi trả lời, để Gmail gom vào cùng một cuộc hội thoại.</summary>
    public string? InReplyTo { get; set; }
    public List<string> References { get; } = new();

    public List<string> AttachmentPaths { get; } = new();
}
