using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Bai5.Models;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Search;
using MailKit.Security;
using MimeKit;

namespace Bai5.Backend
{
    public static class EmailContributionService
    {
        public const string ContributionSubject = "Đóng góp món ăn";

        private static readonly HashSet<string> ImageExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"
        };

        public static (List<string> Urls, Dictionary<string, string> ByFileName) SaveImageAttachments(MimeMessage message, string imageDir, string imageBaseUrl)
        {
            var urls = new List<string>();
            var byFileName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (message == null || string.IsNullOrWhiteSpace(imageDir) || string.IsNullOrWhiteSpace(imageBaseUrl))
                return (urls, byFileName);

            try
            {
                if (!Directory.Exists(imageDir))
                    Directory.CreateDirectory(imageDir);
            }
            catch
            {
                return (urls, byFileName);
            }

            string baseUrl = imageBaseUrl.TrimEnd('/');
            foreach (var attachment in message.Attachments)
            {
                if (attachment is not MimePart part)
                    continue;

                string fileName = part.FileName ?? string.Empty;
                string ext = Path.GetExtension(fileName);
                bool isImageMediaType = string.Equals(part.ContentType?.MediaType, "image", StringComparison.OrdinalIgnoreCase);
                bool isImageExt = !string.IsNullOrEmpty(ext) && ImageExtensions.Contains(ext);
                if (!isImageMediaType && !isImageExt)
                    continue;

                if (string.IsNullOrEmpty(ext))
                    ext = ".jpg";

                string savedName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
                string savedPath = Path.Combine(imageDir, savedName);

                try
                {
                    using var stream = File.Create(savedPath);
                    part.Content.DecodeTo(stream);
                    string savedUrl = $"{baseUrl}/{savedName}";
                    urls.Add(savedUrl);
                    if (!string.IsNullOrWhiteSpace(fileName))
                    {
                        byFileName[fileName.Trim()] = savedUrl;
                    }
                }
                catch { }
            }

            return (urls, byFileName);
        }

        private static bool IsUrlLike(string value)
        {
            return value.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || value.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || value.StartsWith("/");
        }

        public static List<Dish> ParseContributionBody(string body, string contributorName, out int invalidCount)
        {
            return ParseContributionBody(body, contributorName, Array.Empty<string>(), null, out invalidCount);
        }

        public static List<Dish> ParseContributionBody(
            string body,
            string contributorName,
            IReadOnlyList<string> attachedImageUrls,
            out int invalidCount)
        {
            return ParseContributionBody(body, contributorName, attachedImageUrls, null, out invalidCount);
        }

        public static List<Dish> ParseContributionBody(
            string body,
            string contributorName,
            IReadOnlyList<string> attachedImageUrls,
            IReadOnlyDictionary<string, string> attachedImagesByName,
            out int invalidCount)
        {
            invalidCount = 0;
            var result = new List<Dish>();
            if (string.IsNullOrWhiteSpace(body))
                return result;

            var images = attachedImageUrls ?? Array.Empty<string>();
            string normalizedContributor = string.IsNullOrWhiteSpace(contributorName)
                ? "Người ẩn danh"
                : contributorName.Trim();

            var lines = body
                .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l) && !l.StartsWith(">"))
                .ToList();

            if (lines.Count == 0)
                return result;

            bool hasSemicolon = lines.Any(l => l.Contains(';'));
            if (hasSemicolon)
            {
                int imageIndex = 0;
                foreach (string line in lines)
                {
                    string[] parts = line.Split(';');
                    if (parts.Length < 2)
                    {
                        invalidCount++;
                        continue;
                    }

                    string dishName = parts[0].Trim();
                    string secondPart = parts[1].Trim();
                    if (string.IsNullOrWhiteSpace(dishName) || string.IsNullOrWhiteSpace(secondPart))
                    {
                        invalidCount++;
                        continue;
                    }

                    string imageUrl;
                    string description;
                    if (IsUrlLike(secondPart))
                    {
                        imageUrl = secondPart;
                        description = "Đóng góp cộng đồng qua Email";
                    }
                    else if (attachedImagesByName != null &&
                             (attachedImagesByName.TryGetValue(secondPart, out string mappedUrl) ||
                              attachedImagesByName.TryGetValue(Path.GetFileName(secondPart), out mappedUrl)))
                    {
                        imageUrl = mappedUrl;
                        description = "Đóng góp cộng đồng qua Email";
                    }
                    else
                    {
                        description = secondPart;
                        imageUrl = images.Count > 0 ? images[imageIndex++ % images.Count] : string.Empty;
                    }

                    long price = 0;
                    if (parts.Length >= 3)
                    {
                        string digitsOnly = Regex.Replace(parts[2], @"[^\d]", "");
                        if (!string.IsNullOrEmpty(digitsOnly) && long.TryParse(digitsOnly, out long parsedPrice) && parsedPrice >= 0)
                        {
                            price = parsedPrice;
                        }
                    }

                    string address = "Đóng góp qua Email";
                    if (parts.Length >= 4 && !string.IsNullOrWhiteSpace(parts[3]))
                    {
                        address = parts[3].Trim();
                    }

                    result.Add(new Dish
                    {
                        TenMonAn = dishName,
                        HinhAnh = imageUrl,
                        Gia = price,
                        DiaChi = address,
                        MoTa = description,
                        NguoiDongGop = normalizedContributor,
                        NgayTao = DateTime.Now
                    });
                }

                return result;
            }

            // Kiểu nhập mô tả thuần túy kèm ảnh đính kèm
            if (lines.Count == 1)
            {
                result.Add(new Dish
                {
                    TenMonAn = lines[0],
                    HinhAnh = images.Count > 0 ? images[0] : string.Empty,
                    Gia = 0,
                    DiaChi = "Đóng góp qua Email",
                    MoTa = "Đóng góp cộng đồng qua Email",
                    NguoiDongGop = normalizedContributor,
                    NgayTao = DateTime.Now
                });
            }
            else if (images.Count > 1)
            {
                for (int i = 0; i < lines.Count; i++)
                {
                    result.Add(new Dish
                    {
                        TenMonAn = lines[i],
                        HinhAnh = images[i % images.Count],
                        Gia = 0,
                        DiaChi = "Đóng góp qua Email",
                        MoTa = "Đóng góp cộng đồng qua Email",
                        NguoiDongGop = normalizedContributor,
                        NgayTao = DateTime.Now
                    });
                }
            }
            else
            {
                result.Add(new Dish
                {
                    TenMonAn = lines[0],
                    HinhAnh = images.Count > 0 ? images[0] : string.Empty,
                    Gia = 0,
                    DiaChi = "Đóng góp qua Email",
                    MoTa = string.Join("\n", lines.Skip(1)),
                    NguoiDongGop = normalizedContributor,
                    NgayTao = DateTime.Now
                });
            }

            return result;
        }

        public static string ExtractPlainText(MimeMessage message)
        {
            if (message == null) return string.Empty;

            if (!string.IsNullOrWhiteSpace(message.TextBody))
                return message.TextBody;

            if (string.IsNullOrWhiteSpace(message.HtmlBody))
                return string.Empty;

            string html = message.HtmlBody;
            html = Regex.Replace(html, @"<\s*(br|br\s*/)\s*>", "\n", RegexOptions.IgnoreCase);
            html = Regex.Replace(html, @"</\s*(p|div|li|tr)\s*>", "\n", RegexOptions.IgnoreCase);
            html = Regex.Replace(html, @"<[^>]+>", string.Empty);
            return WebUtility.HtmlDecode(html);
        }

        public static async Task<EmailSyncResponse> SyncFromImapAsync(
            EmailSyncRequest req,
            Func<List<Dish>, (int added, int skipped, List<Dish> addedDishes)> persistDishes,
            string imageSaveDir = null,
            string imageBaseUrl = null)
        {
            if (req == null) throw new ArgumentNullException(nameof(req));

            string host = string.IsNullOrWhiteSpace(req.ImapHost) ? "imap.gmail.com" : req.ImapHost.Trim();
            int port = req.ImapPort > 0 ? req.ImapPort : 993;
            string subjectFilter = ContributionSubject;

            var response = new EmailSyncResponse();

            using (var client = new ImapClient())
            {
                client.Timeout = 20000;

                SecureSocketOptions sslOptions = !req.UseSsl
                    ? SecureSocketOptions.None
                    : (port == 993 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.Auto);

                await client.ConnectAsync(host, port, sslOptions);
                await client.AuthenticateAsync(req.Email.Trim(), req.Password);

                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadWrite);

                IList<UniqueId> matchedUids = null;
                try
                {
                    var query = SearchQuery.And(
                        SearchQuery.NotSeen,
                        SearchQuery.SubjectContains(subjectFilter));
                    matchedUids = await inbox.SearchAsync(query);
                    response.EmailsScanned = matchedUids.Count;
                }
                catch
                {
                    matchedUids = null;
                }

                if (matchedUids == null || matchedUids.Count == 0)
                {
                    var unreadUids = await inbox.SearchAsync(SearchQuery.NotSeen);
                    var recentUids = unreadUids.Count > 100
                        ? unreadUids.Skip(unreadUids.Count - 100).ToList()
                        : unreadUids.ToList();

                    response.EmailsScanned = recentUids.Count;
                    matchedUids = new List<UniqueId>();

                    if (recentUids.Count > 0)
                    {
                        var summaries = await inbox.FetchAsync(
                            recentUids,
                            MessageSummaryItems.Envelope | MessageSummaryItems.UniqueId);

                        foreach (var summary in summaries)
                        {
                            string subject = (summary.Envelope?.Subject ?? string.Empty).Trim();
                            if (subject.Equals(subjectFilter, StringComparison.OrdinalIgnoreCase))
                            {
                                matchedUids.Add(summary.UniqueId);
                            }
                        }
                    }
                }

                foreach (var uid in matchedUids)
                {
                    var message = await inbox.GetMessageAsync(uid);
                    string subject = (message.Subject ?? string.Empty).Trim();

                    if (!subject.Equals(subjectFilter, StringComparison.OrdinalIgnoreCase))
                        continue;

                    response.EmailsMatched++;

                    var fromMailbox = message.From.Mailboxes.FirstOrDefault();
                    string contributor = string.IsNullOrWhiteSpace(fromMailbox?.Name)
                        ? "Người ẩn danh"
                        : fromMailbox.Name.Trim();

                    var (attachedImageUrls, attachedImagesByName) = SaveImageAttachments(message, imageSaveDir, imageBaseUrl);
                    string bodyText = ExtractPlainText(message);
                    var parsedDishes = ParseContributionBody(bodyText, contributor, attachedImageUrls, attachedImagesByName, out int invalidLines);
                    response.InvalidLineCount += invalidLines;

                    var (added, skipped, addedDishes) = persistDishes(parsedDishes);
                    response.AddedCount += added;
                    response.SkippedDuplicateCount += skipped;
                    if (addedDishes != null && addedDishes.Count > 0)
                        response.AddedDishes.AddRange(addedDishes);

                    if (req.MarkAsRead)
                    {
                        await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true);
                        response.EmailsMarkedRead++;
                    }

                    string senderAddr = fromMailbox?.Address ?? "unknown";
                    response.Details.Add(
                        $"[{contributor} <{senderAddr}>] Thêm {added} món, bỏ qua trùng {skipped} món" +
                        (invalidLines > 0 ? $", {invalidLines} dòng sai định dạng." : "."));
                }

                await client.DisconnectAsync(true);
            }

            response.Message = response.EmailsMatched == 0
                ? $"Đã quét {response.EmailsScanned} email chưa đọc nhưng không có email nào có tiêu đề \"{subjectFilter}\"."
                : $"Đã xử lý {response.EmailsMatched} email đóng góp: thêm mới {response.AddedCount} món, bỏ qua {response.SkippedDuplicateCount} món trùng.";

            return response;
        }

        public static async Task<EmailSendResponse> SendContributionAsync(
            EmailSendContributionRequest req,
            CancellationToken cancellationToken = default)
        {
            if (req == null) throw new ArgumentNullException(nameof(req));

            string host = string.IsNullOrWhiteSpace(req.SmtpHost) ? "smtp.gmail.com" : req.SmtpHost.Trim();
            int port = req.SmtpPort > 0 ? req.SmtpPort : 587;
            SecureSocketOptions securityOption =
                string.Equals(req.SecurityMode, "SslOnConnect", StringComparison.OrdinalIgnoreCase) || port == 465
                    ? SecureSocketOptions.SslOnConnect
                    : SecureSocketOptions.StartTls;

            using var logStream = new MemoryStream();
            using var logger = new ProtocolLogger(logStream, leaveOpen: true)
            {
                RedactSecrets = true
            };

            try
            {
                var message = BuildContributionMessage(req);

                using var client = new SmtpClient(logger);
                await client.ConnectAsync(host, port, securityOption, cancellationToken);
                await client.AuthenticateAsync(req.SenderEmail.Trim(), req.Password, cancellationToken);
                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                string logText = Encoding.UTF8.GetString(logStream.ToArray());
                return new EmailSendResponse
                {
                    Success = true,
                    Message = "Gửi email đóng góp món ăn thành công!",
                    ProtocolLog = logText
                };
            }
            catch (AuthenticationException ex)
            {
                string logText = Encoding.UTF8.GetString(logStream.ToArray());
                string msg =
                    "Xác thực thất bại (535 Authentication failed). " +
                    "Với Gmail, hãy bật Xác minh 2 bước và tạo App Password tại https://myaccount.google.com/apppasswords.\n\n" +
                    $"Chi tiết: {ex.Message}";
                return new EmailSendResponse
                {
                    Success = false,
                    Message = msg,
                    ProtocolLog = logText
                };
            }
            catch (SmtpCommandException ex)
            {
                string logText = Encoding.UTF8.GetString(logStream.ToArray());
                int code = (int)ex.StatusCode;
                string category = code is >= 400 and < 500
                    ? "Lỗi tạm thời (4xx - có thể thử lại sau)"
                    : code >= 500
                        ? "Lỗi vĩnh viễn (5xx - kiểm tra lại địa chỉ/nội dung)"
                        : "Lỗi lệnh SMTP";
                return new EmailSendResponse
                {
                    Success = false,
                    Message = $"Máy chủ trả về mã {code} ({category}): {ex.Message}",
                    ProtocolLog = logText
                };
            }
            catch (Exception ex) when (ex is FormatException || ex is ParseException)
            {
                string logText = Encoding.UTF8.GetString(logStream.ToArray());
                return new EmailSendResponse
                {
                    Success = false,
                    Message = $"Định dạng địa chỉ email không hợp lệ: {ex.Message}",
                    ProtocolLog = logText
                };
            }
            catch (Exception ex)
            {
                string logText = Encoding.UTF8.GetString(logStream.ToArray());
                return new EmailSendResponse
                {
                    Success = false,
                    Message = $"Không thể gửi email: {ex.Message}",
                    ProtocolLog = logText
                };
            }
        }

        private static MimeMessage BuildContributionMessage(EmailSendContributionRequest req)
        {
            var message = new MimeMessage();

            var fromAddress = string.IsNullOrWhiteSpace(req.SenderName)
                ? MailboxAddress.Parse(req.SenderEmail.Trim())
                : new MailboxAddress(req.SenderName.Trim(), req.SenderEmail.Trim());
            message.From.Add(fromAddress);

            var recipientEntries = (req.Recipients ?? string.Empty)
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (string entry in recipientEntries)
            {
                message.To.Add(MailboxAddress.Parse(entry));
            }

            if (message.To.Count == 0)
            {
                throw new FormatException("Chưa có địa chỉ người nhận hợp lệ.");
            }

            message.Subject = ContributionSubject;

            var bodyBuilder = new BodyBuilder
            {
                TextBody = req.Body ?? string.Empty
            };

            if (req.Attachments != null)
            {
                foreach (var att in req.Attachments)
                {
                    if (att == null || string.IsNullOrWhiteSpace(att.FileName) || string.IsNullOrWhiteSpace(att.ContentBase64))
                        continue;

                    byte[] bytes = Convert.FromBase64String(att.ContentBase64);
                    bodyBuilder.Attachments.Add(att.FileName.Trim(), bytes);
                }
            }

            message.Body = bodyBuilder.ToMessageBody();
            return message;
        }
    }
}
