using System.Globalization;
using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;

namespace Bai4;

public partial class Form1 : Form
{
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 465;
    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

    private sealed record PhimInfo(string TenPhim, int GiaVe, string[] PhongChieu, string Slogan);

    private readonly List<PhimInfo> _dsPhim =
    [
        new("Đào, phở và piano", 65_000, ["Phòng 1", "Phòng 2"], "Chúc bạn có những phút giây xem phim trọn vẹn và ý nghĩa!"),
        new("Mai", 75_000, ["Phòng 1", "Phòng 2", "Phòng 3"], "Cảm ơn bạn đã lựa chọn rạp của chúng tôi — chúc bạn xem phim vui vẻ!"),
        new("Lật mặt 7", 85_000, ["Phòng 2", "Phòng 3"], "Chúc bạn có một buổi tối tuyệt vời cùng gia đình và bạn bè!")
    ];

    private readonly CheckBox[] _seatButtons;
    private readonly Dictionary<string, HashSet<string>> _bookedSeats = new();
    private readonly Dictionary<string, string> _posterByMovie = new();
    private bool _suppressSeatEvents;

    public Form1()
    {
        InitializeComponent();
        _seatButtons =
        [
            chkA1, chkA2, chkA3, chkA4, chkA5,
            chkB1, chkB2, chkB3, chkB4, chkB5,
            chkC1, chkC2, chkC3, chkC4, chkC5
        ];

        cboPhim.DisplayMember = nameof(PhimInfo.TenPhim);
        cboPhim.DataSource = _dsPhim;
    }

    private PhimInfo? CurrentPhim => cboPhim.SelectedItem as PhimInfo;
    private string? CurrentPhong => cboPhongChieu.SelectedItem as string;
    private string? CurrentKey =>
        CurrentPhim is not null && CurrentPhong is not null
            ? $"{CurrentPhim.TenPhim}|{CurrentPhong}"
            : null;

    private void cboPhim_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (CurrentPhim is not { } phim)
            return;

        cboPhongChieu.DataSource = phim.PhongChieu.ToArray();
        txtSlogan.Text = phim.Slogan;
        LoadPoster(_posterByMovie.TryGetValue(phim.TenPhim, out var path) ? path : null);
        RefreshSeats();
    }

    private void cboPhongChieu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RefreshSeats();
    }

    private void btnChonPoster_Click(object? sender, EventArgs e)
    {
        if (CurrentPhim is not { } phim)
            return;

        using var dialog = new OpenFileDialog
        {
            Title = "Chọn poster phim",
            Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            LoadPoster(dialog.FileName);
            _posterByMovie[phim.TenPhim] = dialog.FileName;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể mở file ảnh poster: {ex.Message}",
                "Lỗi tải ảnh",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void LoadPoster(string? filePath)
    {
        var oldImage = picPoster.Image;
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
        {
            picPoster.Image = null;
            oldImage?.Dispose();
            return;
        }

        // Load through MemoryStream + Bitmap copy so the file on disk is never locked.
        var bytes = File.ReadAllBytes(filePath);
        using var ms = new MemoryStream(bytes);
        using var temp = Image.FromStream(ms);
        picPoster.Image = new Bitmap(temp);
        oldImage?.Dispose();
    }

    private void Seat_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressSeatEvents || sender is not CheckBox seat)
            return;

        StyleSeat(seat, booked: false);
        UpdateSummary();
    }

    private void RefreshSeats()
    {
        HashSet<string>? booked = null;
        if (CurrentKey is { } key)
            _bookedSeats.TryGetValue(key, out booked);

        _suppressSeatEvents = true;
        foreach (var seat in _seatButtons)
        {
            bool isBooked = booked?.Contains(seat.Text) == true;
            seat.Checked = false;
            seat.Enabled = !isBooked;
            StyleSeat(seat, isBooked);
        }
        _suppressSeatEvents = false;
        UpdateSummary();
    }

    private static void StyleSeat(CheckBox seat, bool booked)
    {
        if (booked)
        {
            seat.BackColor = Color.IndianRed;
            seat.ForeColor = Color.White;
        }
        else if (seat.Checked)
        {
            seat.BackColor = Color.SteelBlue;
            seat.ForeColor = Color.White;
        }
        else
        {
            seat.BackColor = SystemColors.Control;
            seat.ForeColor = SystemColors.ControlText;
        }
    }

    private List<string> GetSelectedSeats() =>
        _seatButtons.Where(s => s.Enabled && s.Checked).Select(s => s.Text).ToList();

    private void UpdateSummary()
    {
        var seats = GetSelectedSeats();
        txtGheDaChon.Text = string.Join(", ", seats);
        var total = seats.Count * (CurrentPhim?.GiaVe ?? 0);
        txtTongTien.Text = total > 0 ? $"{total.ToString("N0", ViCulture)} đ" : string.Empty;
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        ClearBookingInputs();
    }

    private void ClearBookingInputs()
    {
        txtHoTen.Clear();
        txtEmail.Clear();
        RefreshSeats();
        txtHoTen.Focus();
    }

    private async void btnDatVe_Click(object? sender, EventArgs e)
    {
        var customerName = txtHoTen.Text.Trim();
        var customerEmail = txtEmail.Text.Trim();
        var senderEmail = txtSenderEmail.Text.Trim();
        var appPassword = txtAppPassword.Text.Trim();
        var slogan = txtSlogan.Text.Trim();
        var selectedSeats = GetSelectedSeats();

        if (string.IsNullOrEmpty(customerName))
        {
            ShowWarning("Vui lòng nhập họ và tên khách hàng.");
            return;
        }
        if (!MailboxAddress.TryParse(customerEmail, out _))
        {
            ShowWarning("Email khách hàng không hợp lệ.");
            return;
        }
        if (CurrentPhim is not { } phim || CurrentPhong is not { } phong || CurrentKey is not { } key)
        {
            ShowWarning("Vui lòng chọn phim và phòng chiếu.");
            return;
        }
        if (selectedSeats.Count == 0)
        {
            ShowWarning("Vui lòng chọn ít nhất 1 ghế.");
            return;
        }
        if (!MailboxAddress.TryParse(senderEmail, out _))
        {
            ShowWarning("Vui lòng nhập Email Gmail gửi xác nhận hợp lệ.");
            return;
        }
        if (string.IsNullOrEmpty(appPassword))
        {
            ShowWarning("Vui lòng nhập App Password của tài khoản Gmail gửi.");
            return;
        }

        var total = selectedSeats.Count * phim.GiaVe;
        _posterByMovie.TryGetValue(phim.TenPhim, out var posterPath);
        if (!string.IsNullOrEmpty(posterPath) && !File.Exists(posterPath))
            posterPath = null;

        SetBusy(true);
        try
        {
            using var message = BuildConfirmationMessage(
                senderEmail,
                customerName,
                customerEmail,
                phim.TenPhim,
                phong,
                selectedSeats,
                total,
                slogan,
                posterPath);

            await Task.Run(() =>
            {
                using var client = new SmtpClient();
                client.Connect(SmtpHost, SmtpPort, true);
                client.Authenticate(senderEmail, appPassword);
                // MailKit 5.x wraps MimeMessage in SmtpSendRequest (use client.Send(message) on MailKit 4.x).
                client.Send(new SmtpSendRequest(message));
                client.Disconnect(true);
            });

            if (!_bookedSeats.TryGetValue(key, out var bookedSet))
            {
                bookedSet = new HashSet<string>();
                _bookedSeats[key] = bookedSet;
            }
            foreach (var seat in selectedSeats)
                bookedSet.Add(seat);

            ClearBookingInputs();
            MessageBox.Show(
                $"Đặt vé thành công!\nĐã gửi 1 email xác nhận đến {customerEmail} cho các ghế: {string.Join(", ", selectedSeats)}.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (AuthenticationException)
        {
            MessageBox.Show(
                "Xác thực Gmail gửi thất bại. Hãy kiểm tra lại Email gửi và dùng App Password (16 ký tự).",
                "Lỗi đăng nhập SMTP",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Gửi email xác nhận thất bại (chưa đánh dấu giữ ghế): {ex.Message}",
                "Lỗi gửi mail",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    internal static MimeMessage BuildConfirmationMessage(
        string senderEmail,
        string customerName,
        string customerEmail,
        string movieName,
        string roomName,
        IReadOnlyCollection<string> seats,
        int totalAmount,
        string slogan,
        string? posterPath)
    {
        var seatList = string.Join(", ", seats);
        var formattedTotal = $"{totalAmount.ToString("N0", ViCulture)} đ";
        var safeSlogan = string.IsNullOrWhiteSpace(slogan) ? "Chúc bạn xem phim vui vẻ!" : slogan;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Phòng vé", senderEmail));
        message.To.Add(new MailboxAddress(customerName, customerEmail));
        message.Subject = $"Xác nhận đặt vé: {movieName} ({roomName})";

        var builder = new BodyBuilder
        {
            TextBody =
                $"Xin chào {customerName},\n" +
                $"Bạn đã đặt vé thành công:\n" +
                $"- Phim: {movieName}\n" +
                $"- Phòng chiếu: {roomName}\n" +
                $"- Số ghế: {seatList}\n" +
                $"- Tổng tiền: {formattedTotal}\n\n" +
                $"{safeSlogan}"
        };

        string posterHtml = string.Empty;
        if (!string.IsNullOrEmpty(posterPath) && File.Exists(posterPath))
        {
            var image = builder.LinkedResources.Add(posterPath);
            image.ContentId = MimeUtils.GenerateMessageId();
            posterHtml = $"<div style=\"text-align:center;margin-bottom:16px;\"><img src=\"cid:{image.ContentId}\" alt=\"Poster\" style=\"max-width:260px;border-radius:6px;\" /></div>";
        }

        builder.HtmlBody =
            "<div style=\"font-family:Segoe UI,Arial,sans-serif;max-width:520px;margin:0 auto;border:1px solid #ddd;border-radius:8px;padding:20px;color:#222;\">" +
            "<h2 style=\"margin-top:0;color:#1d4ed8;text-align:center;\">XÁC NHẬN ĐẶT VÉ</h2>" +
            posterHtml +
            $"<p><strong>Khách hàng:</strong> {WebUtility.HtmlEncode(customerName)}</p>" +
            $"<p><strong>Phim:</strong> {WebUtility.HtmlEncode(movieName)}</p>" +
            $"<p><strong>Phòng chiếu:</strong> {WebUtility.HtmlEncode(roomName)}</p>" +
            $"<p><strong>Số ghế:</strong> {WebUtility.HtmlEncode(seatList)}</p>" +
            $"<p><strong>Tổng tiền:</strong> {WebUtility.HtmlEncode(formattedTotal)}</p>" +
            $"<hr style=\"border:none;border-top:1px solid #eee;margin:16px 0;\" />" +
            $"<p style=\"font-style:italic;text-align:center;color:#555;\">{WebUtility.HtmlEncode(safeSlogan)}</p>" +
            "</div>";

        message.Body = builder.ToMessageBody();
        return message;
    }

    private void SetBusy(bool busy)
    {
        btnDatVe.Enabled = !busy;
        btnLamMoi.Enabled = !busy;
        btnChonPoster.Enabled = !busy;
        cboPhim.Enabled = !busy;
        cboPhongChieu.Enabled = !busy;
        btnDatVe.Text = busy ? "Đang gửi..." : "Đặt vé && Gửi mail";
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void ShowWarning(string text)
    {
        MessageBox.Show(text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
    {
        picPoster.Image?.Dispose();
        picPoster.Image = null;
    }
}
