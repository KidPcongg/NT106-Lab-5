using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Bai5.Models
{
    public class User
    {
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("password_hash")]
        public string PasswordHash { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = string.Empty;

        [JsonPropertyName("phone")]
        public string Phone { get; set; } = string.Empty;

        [JsonPropertyName("birthday")]
        public string Birthday { get; set; } = string.Empty;

        [JsonPropertyName("language")]
        public string Language { get; set; } = "vi";

        [JsonPropertyName("sex")]
        public string Sex { get; set; } = "Male";
    }

    public class Dish
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("ten_mon_an")]
        public string TenMonAn { get; set; } = string.Empty;

        [JsonPropertyName("gia")]
        public long Gia { get; set; }

        [JsonPropertyName("dia_chi")]
        public string DiaChi { get; set; } = string.Empty;

        [JsonPropertyName("hinh_anh")]
        public string HinhAnh { get; set; } = string.Empty;

        [JsonPropertyName("mo_ta")]
        public string MoTa { get; set; } = string.Empty;

        [JsonPropertyName("nguoi_dong_gop")]
        public string NguoiDongGop { get; set; } = string.Empty;

        [JsonPropertyName("ngay_tao")]
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }

    public class PaginationInfo
    {
        [JsonPropertyName("current_page")]
        public int CurrentPage { get; set; } = 1;

        [JsonPropertyName("page_size")]
        public int PageSize { get; set; } = 5;

        [JsonPropertyName("total")]
        public int Total { get; set; } = 0;

        [JsonPropertyName("total_pages")]
        public int TotalPages { get; set; } = 1;
    }

    public class PagedDishResponse
    {
        [JsonPropertyName("data")]
        public List<Dish> Data { get; set; } = new List<Dish>();

        [JsonPropertyName("pagination")]
        public PaginationInfo Pagination { get; set; } = new PaginationInfo();
    }

    public class AuthTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; } = "bearer";

        [JsonPropertyName("detail")]
        public string Detail { get; set; } = string.Empty;
    }

    public class SignUpRequest
    {
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = string.Empty;

        [JsonPropertyName("phone")]
        public string Phone { get; set; } = string.Empty;

        [JsonPropertyName("birthday")]
        public string Birthday { get; set; } = string.Empty;

        [JsonPropertyName("language")]
        public string Language { get; set; } = "vi";

        [JsonPropertyName("sex")]
        public string Sex { get; set; } = "Male";
    }

    public class AddDishRequest
    {
        [JsonPropertyName("ten_mon_an")]
        public string TenMonAn { get; set; } = string.Empty;

        [JsonPropertyName("gia")]
        public long Gia { get; set; }

        [JsonPropertyName("dia_chi")]
        public string DiaChi { get; set; } = string.Empty;

        [JsonPropertyName("hinh_anh")]
        public string HinhAnh { get; set; } = string.Empty;

        [JsonPropertyName("mo_ta")]
        public string MoTa { get; set; } = string.Empty;
    }

    public class ApiDatabaseModel
    {
        public List<User> Users { get; set; } = new List<User>();
        public List<Dish> Dishes { get; set; } = new List<Dish>();
    }

    public class EmailSyncRequest
    {
        [JsonPropertyName("imap_host")]
        public string ImapHost { get; set; } = "imap.gmail.com";

        [JsonPropertyName("imap_port")]
        public int ImapPort { get; set; } = 993;

        [JsonPropertyName("use_ssl")]
        public bool UseSsl { get; set; } = true;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        [JsonPropertyName("subject_filter")]
        public string SubjectFilter { get; set; } = "Đóng góp món ăn";

        [JsonPropertyName("mark_as_read")]
        public bool MarkAsRead { get; set; } = true;
    }

    public class EmailSyncResponse
    {
        [JsonPropertyName("emails_scanned")]
        public int EmailsScanned { get; set; }

        [JsonPropertyName("emails_matched")]
        public int EmailsMatched { get; set; }

        [JsonPropertyName("emails_marked_read")]
        public int EmailsMarkedRead { get; set; }

        [JsonPropertyName("added_count")]
        public int AddedCount { get; set; }

        [JsonPropertyName("skipped_duplicate_count")]
        public int SkippedDuplicateCount { get; set; }

        [JsonPropertyName("invalid_line_count")]
        public int InvalidLineCount { get; set; }

        [JsonPropertyName("added_dishes")]
        public List<Dish> AddedDishes { get; set; } = new List<Dish>();

        [JsonPropertyName("details")]
        public List<string> Details { get; set; } = new List<string>();

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }

    public class EmailAttachmentDto
    {
        [JsonPropertyName("file_name")]
        public string FileName { get; set; } = string.Empty;

        [JsonPropertyName("content_base64")]
        public string ContentBase64 { get; set; } = string.Empty;
    }

    public class EmailSendContributionRequest
    {
        [JsonPropertyName("smtp_host")]
        public string SmtpHost { get; set; } = "smtp.gmail.com";

        [JsonPropertyName("smtp_port")]
        public int SmtpPort { get; set; } = 587;

        [JsonPropertyName("security_mode")]
        public string SecurityMode { get; set; } = "StartTls";

        [JsonPropertyName("sender_name")]
        public string SenderName { get; set; } = string.Empty;

        [JsonPropertyName("sender_email")]
        public string SenderEmail { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        [JsonPropertyName("recipients")]
        public string Recipients { get; set; } = string.Empty;

        [JsonPropertyName("subject")]
        public string Subject { get; set; } = "Đóng góp món ăn";

        [JsonPropertyName("body")]
        public string Body { get; set; } = string.Empty;

        [JsonPropertyName("attachments")]
        public List<EmailAttachmentDto> Attachments { get; set; } = new List<EmailAttachmentDto>();
    }

    public class EmailSendResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("protocol_log")]
        public string ProtocolLog { get; set; } = string.Empty;
    }

    public class EmailClientConfig
    {
        public string ImapHost { get; set; } = "imap.gmail.com";
        public int ImapPort { get; set; } = 993;
        public bool ImapUseSsl { get; set; } = true;
        public string ImapEmail { get; set; } = string.Empty;
        public string ImapPassword { get; set; } = string.Empty;
        public string SubjectFilter { get; set; } = "Đóng góp món ăn";
        public bool MarkAsRead { get; set; } = true;

        public string SmtpHost { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
        public int SmtpSecurityIndex { get; set; } = 0;
        public string SmtpSenderName { get; set; } = string.Empty;
        public string SmtpSenderEmail { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;
        public string SmtpRecipientEmail { get; set; } = string.Empty;

        public bool RememberConfig { get; set; } = true;
    }
}
