using MimeKit;

namespace EmailClient.Helpers;

/// <summary>Đọc tên và lưu tệp đính kèm của thư nhận được.</summary>
public static class AttachmentHelper
{
    public static string GetFileName(MimeEntity entity)
    {
        string name = entity switch
        {
            MimePart part when !string.IsNullOrWhiteSpace(part.FileName) => part.FileName,
            MessagePart messagePart => (string.IsNullOrWhiteSpace(messagePart.Message?.Subject)
                                           ? "thu-dinh-kem"
                                           : messagePart.Message!.Subject) + ".eml",
            _ => "tep-dinh-kem",
        };
        return SanitizeFileName(name);
    }

    public static void SaveTo(MimeEntity entity, string path)
    {
        using FileStream stream = File.Create(path);
        switch (entity)
        {
            case MimePart { Content: not null } part:
                part.Content.DecodeTo(stream); // giải mã base64/quoted-printable về byte gốc
                break;
            case MessagePart { Message: not null } messagePart:
                messagePart.Message.WriteTo(stream);
                break;
        }
    }

    /// <summary>Lưu tất cả tệp vào một thư mục, tự đổi tên nếu trùng. Trả về danh sách đường dẫn đã lưu.</summary>
    public static List<string> SaveAll(IEnumerable<MimeEntity> entities, string folder)
    {
        var saved = new List<string>();
        foreach (MimeEntity entity in entities)
        {
            string path = GetUniquePath(folder, GetFileName(entity));
            SaveTo(entity, path);
            saved.Add(path);
        }
        return saved;
    }

    /// <summary>Lưu tệp đính kèm ra thư mục tạm, dùng khi chuyển tiếp thư.</summary>
    public static List<string> ExtractToTempFolder(IEnumerable<MimeEntity> entities) =>
        SaveAll(entities, TempFiles.CreateFolder("fwd"));

    private static string GetUniquePath(string folder, string fileName)
    {
        string path = Path.Combine(folder, fileName);
        string baseName = Path.GetFileNameWithoutExtension(fileName);
        string extension = Path.GetExtension(fileName);

        for (int i = 1; File.Exists(path); i++)
        {
            path = Path.Combine(folder, $"{baseName} ({i}){extension}");
        }
        return path;
    }

    private static string SanitizeFileName(string name)
    {
        foreach (char invalid in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(invalid, '_');
        }
        return name.Length > 150 ? name[..150] : name;
    }
}
