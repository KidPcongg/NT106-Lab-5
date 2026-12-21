using System.Text;

namespace EmailClient.Helpers;

/// <summary>Quản lý tệp tạm của ứng dụng trong %TEMP%\EmailClient.</summary>
public static class TempFiles
{
    public static string Root { get; } = Path.Combine(Path.GetTempPath(), "EmailClient");

    /// <summary>Ghi HTML ra tệp UTF-8 có BOM (để WebView2 nhận đúng bảng mã tiếng Việt).</summary>
    public static string WriteHtml(string html)
    {
        Directory.CreateDirectory(Root);
        string path = Path.Combine(Root, $"mail-{Guid.NewGuid():N}.html");
        File.WriteAllText(path, html, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return path;
    }

    public static string CreateFolder(string prefix)
    {
        string path = Path.Combine(Root, $"{prefix}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    public static void TryDelete(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Tệp đang bị khoá: sẽ được dọn ở lần chạy sau.
        }
    }

    public static void CleanupAll()
    {
        try
        {
            if (Directory.Exists(Root))
            {
                Directory.Delete(Root, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Bỏ qua: không ảnh hưởng chức năng.
        }
    }
}
