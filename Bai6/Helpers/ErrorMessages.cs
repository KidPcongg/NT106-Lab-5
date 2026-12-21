using System.Net.Sockets;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace EmailClient.Helpers;

/// <summary>Đổi exception kỹ thuật thành thông báo dễ hiểu cho người dùng.</summary>
public static class ErrorMessages
{
    public static string Describe(Exception ex) => ex switch
    {
        AuthenticationException =>
            "Đăng nhập thất bại: sai email hoặc App Password.\n\n" +
            "Gmail không cho dùng mật khẩu tài khoản Google ở đây. Hãy bật xác minh 2 bước rồi tạo App Password " +
            "(16 ký tự) tại https://myaccount.google.com/apppasswords.",

        SslHandshakeException =>
            "Không thiết lập được kết nối bảo mật SSL/TLS.\n" +
            "Kiểm tra lại cổng: IMAP 993, SMTP 465 (hoặc 587).",

        SocketException socket =>
            $"Không kết nối được tới máy chủ ({socket.SocketErrorCode}).\n" +
            "Kiểm tra lại tên máy chủ, cổng và kết nối mạng.",

        SmtpCommandException smtp =>
            $"Máy chủ SMTP từ chối yêu cầu: {smtp.Message} (mã {(int)smtp.StatusCode}).",

        SmtpProtocolException =>
            "Lỗi giao thức khi gửi thư. Vui lòng thử lại.",

        ImapCommandException imap =>
            $"Máy chủ IMAP báo lỗi: {imap.Message}",

        ServiceNotConnectedException or ImapProtocolException or IOException =>
            "Mất kết nối tới máy chủ mail. Vui lòng thử lại.",

        OperationCanceledException =>
            "Thao tác đã bị huỷ.",

        _ => ex.Message,
    };
}
