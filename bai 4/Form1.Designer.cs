namespace Bai4;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        grpThongTin = new GroupBox();
        txtSlogan = new TextBox();
        lblSlogan = new Label();
        btnChonPoster = new Button();
        picPoster = new PictureBox();
        lblPoster = new Label();
        cboPhongChieu = new ComboBox();
        lblPhong = new Label();
        cboPhim = new ComboBox();
        lblPhim = new Label();
        txtEmail = new TextBox();
        lblEmail = new Label();
        txtHoTen = new TextBox();
        lblHoTen = new Label();
        grpChonGhe = new GroupBox();
        txtTongTien = new TextBox();
        lblTongTien = new Label();
        txtGheDaChon = new TextBox();
        lblGheDaChon = new Label();
        chkC5 = new CheckBox();
        chkC4 = new CheckBox();
        chkC3 = new CheckBox();
        chkC2 = new CheckBox();
        chkC1 = new CheckBox();
        chkB5 = new CheckBox();
        chkB4 = new CheckBox();
        chkB3 = new CheckBox();
        chkB2 = new CheckBox();
        chkB1 = new CheckBox();
        chkA5 = new CheckBox();
        chkA4 = new CheckBox();
        chkA3 = new CheckBox();
        chkA2 = new CheckBox();
        chkA1 = new CheckBox();
        lblManHinh = new Label();
        grpGuiEmail = new GroupBox();
        btnLamMoi = new Button();
        btnDatVe = new Button();
        lblLuuY = new Label();
        grpSmtp = new GroupBox();
        txtAppPassword = new TextBox();
        lblAppPassword = new Label();
        txtSenderEmail = new TextBox();
        lblSenderEmail = new Label();
        grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picPoster).BeginInit();
        grpChonGhe.SuspendLayout();
        grpGuiEmail.SuspendLayout();
        grpSmtp.SuspendLayout();
        SuspendLayout();
        //
        // grpThongTin
        //
        grpThongTin.Controls.Add(txtSlogan);
        grpThongTin.Controls.Add(lblSlogan);
        grpThongTin.Controls.Add(btnChonPoster);
        grpThongTin.Controls.Add(picPoster);
        grpThongTin.Controls.Add(lblPoster);
        grpThongTin.Controls.Add(cboPhongChieu);
        grpThongTin.Controls.Add(lblPhong);
        grpThongTin.Controls.Add(cboPhim);
        grpThongTin.Controls.Add(lblPhim);
        grpThongTin.Controls.Add(txtEmail);
        grpThongTin.Controls.Add(lblEmail);
        grpThongTin.Controls.Add(txtHoTen);
        grpThongTin.Controls.Add(lblHoTen);
        grpThongTin.Location = new Point(16, 16);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Size = new Size(390, 528);
        grpThongTin.TabIndex = 0;
        grpThongTin.TabStop = false;
        grpThongTin.Text = "Thông tin đặt vé";
        //
        // lblHoTen
        //
        lblHoTen.AutoSize = true;
        lblHoTen.Location = new Point(18, 34);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.Size = new Size(69, 17);
        lblHoTen.TabIndex = 0;
        lblHoTen.Text = "Họ và tên:";
        //
        // txtHoTen
        //
        txtHoTen.Location = new Point(18, 56);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(354, 25);
        txtHoTen.TabIndex = 1;
        //
        // lblEmail
        //
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(18, 92);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(116, 17);
        lblEmail.TabIndex = 2;
        lblEmail.Text = "Email khách hàng:";
        //
        // txtEmail
        //
        txtEmail.Location = new Point(18, 114);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(354, 25);
        txtEmail.TabIndex = 3;
        //
        // lblPhim
        //
        lblPhim.AutoSize = true;
        lblPhim.Location = new Point(18, 150);
        lblPhim.Name = "lblPhim";
        lblPhim.Size = new Size(73, 17);
        lblPhim.TabIndex = 4;
        lblPhim.Text = "Chọn phim:";
        //
        // cboPhim
        //
        cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhim.FormattingEnabled = true;
        cboPhim.Location = new Point(18, 172);
        cboPhim.Name = "cboPhim";
        cboPhim.Size = new Size(354, 25);
        cboPhim.TabIndex = 5;
        cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
        //
        // lblPhong
        //
        lblPhong.AutoSize = true;
        lblPhong.Location = new Point(18, 208);
        lblPhong.Name = "lblPhong";
        lblPhong.Size = new Size(84, 17);
        lblPhong.TabIndex = 6;
        lblPhong.Text = "Phòng chiếu:";
        //
        // cboPhongChieu
        //
        cboPhongChieu.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhongChieu.FormattingEnabled = true;
        cboPhongChieu.Location = new Point(18, 230);
        cboPhongChieu.Name = "cboPhongChieu";
        cboPhongChieu.Size = new Size(354, 25);
        cboPhongChieu.TabIndex = 7;
        cboPhongChieu.SelectedIndexChanged += cboPhongChieu_SelectedIndexChanged;
        //
        // lblPoster
        //
        lblPoster.AutoSize = true;
        lblPoster.Location = new Point(18, 266);
        lblPoster.Name = "lblPoster";
        lblPoster.Size = new Size(82, 17);
        lblPoster.TabIndex = 8;
        lblPoster.Text = "Poster phim:";
        //
        // picPoster
        //
        picPoster.BackColor = SystemColors.Window;
        picPoster.BorderStyle = BorderStyle.FixedSingle;
        picPoster.Location = new Point(18, 288);
        picPoster.Name = "picPoster";
        picPoster.Size = new Size(165, 220);
        picPoster.SizeMode = PictureBoxSizeMode.Zoom;
        picPoster.TabIndex = 9;
        picPoster.TabStop = false;
        //
        // btnChonPoster
        //
        btnChonPoster.Location = new Point(198, 288);
        btnChonPoster.Name = "btnChonPoster";
        btnChonPoster.Size = new Size(174, 32);
        btnChonPoster.TabIndex = 10;
        btnChonPoster.Text = "Chọn poster...";
        btnChonPoster.UseVisualStyleBackColor = true;
        btnChonPoster.Click += btnChonPoster_Click;
        //
        // lblSlogan
        //
        lblSlogan.AutoSize = true;
        lblSlogan.Location = new Point(198, 332);
        lblSlogan.Name = "lblSlogan";
        lblSlogan.Size = new Size(105, 17);
        lblSlogan.TabIndex = 11;
        lblSlogan.Text = "Slogan / Lời chúc:";
        //
        // txtSlogan
        //
        txtSlogan.Location = new Point(198, 354);
        txtSlogan.Multiline = true;
        txtSlogan.Name = "txtSlogan";
        txtSlogan.ScrollBars = ScrollBars.Vertical;
        txtSlogan.Size = new Size(174, 154);
        txtSlogan.TabIndex = 12;
        //
        // grpChonGhe
        //
        grpChonGhe.Controls.Add(txtTongTien);
        grpChonGhe.Controls.Add(lblTongTien);
        grpChonGhe.Controls.Add(txtGheDaChon);
        grpChonGhe.Controls.Add(lblGheDaChon);
        grpChonGhe.Controls.Add(chkC5);
        grpChonGhe.Controls.Add(chkC4);
        grpChonGhe.Controls.Add(chkC3);
        grpChonGhe.Controls.Add(chkC2);
        grpChonGhe.Controls.Add(chkC1);
        grpChonGhe.Controls.Add(chkB5);
        grpChonGhe.Controls.Add(chkB4);
        grpChonGhe.Controls.Add(chkB3);
        grpChonGhe.Controls.Add(chkB2);
        grpChonGhe.Controls.Add(chkB1);
        grpChonGhe.Controls.Add(chkA5);
        grpChonGhe.Controls.Add(chkA4);
        grpChonGhe.Controls.Add(chkA3);
        grpChonGhe.Controls.Add(chkA2);
        grpChonGhe.Controls.Add(chkA1);
        grpChonGhe.Controls.Add(lblManHinh);
        grpChonGhe.Location = new Point(422, 16);
        grpChonGhe.Name = "grpChonGhe";
        grpChonGhe.Size = new Size(482, 374);
        grpChonGhe.TabIndex = 1;
        grpChonGhe.TabStop = false;
        grpChonGhe.Text = "Chọn ghế";
        //
        // lblManHinh
        //
        lblManHinh.BackColor = Color.FromArgb(64, 64, 64);
        lblManHinh.ForeColor = Color.White;
        lblManHinh.Location = new Point(23, 32);
        lblManHinh.Name = "lblManHinh";
        lblManHinh.Size = new Size(436, 30);
        lblManHinh.TabIndex = 0;
        lblManHinh.Text = "MÀN HÌNH";
        lblManHinh.TextAlign = ContentAlignment.MiddleCenter;
        //
        // chkA1
        //
        chkA1.Appearance = Appearance.Button;
        chkA1.FlatStyle = FlatStyle.Flat;
        chkA1.Location = new Point(23, 86);
        chkA1.Name = "chkA1";
        chkA1.Size = new Size(76, 48);
        chkA1.TabIndex = 1;
        chkA1.Text = "A1";
        chkA1.TextAlign = ContentAlignment.MiddleCenter;
        chkA1.UseVisualStyleBackColor = true;
        chkA1.CheckedChanged += Seat_CheckedChanged;
        //
        // chkA2
        //
        chkA2.Appearance = Appearance.Button;
        chkA2.FlatStyle = FlatStyle.Flat;
        chkA2.Location = new Point(113, 86);
        chkA2.Name = "chkA2";
        chkA2.Size = new Size(76, 48);
        chkA2.TabIndex = 2;
        chkA2.Text = "A2";
        chkA2.TextAlign = ContentAlignment.MiddleCenter;
        chkA2.UseVisualStyleBackColor = true;
        chkA2.CheckedChanged += Seat_CheckedChanged;
        //
        // chkA3
        //
        chkA3.Appearance = Appearance.Button;
        chkA3.FlatStyle = FlatStyle.Flat;
        chkA3.Location = new Point(203, 86);
        chkA3.Name = "chkA3";
        chkA3.Size = new Size(76, 48);
        chkA3.TabIndex = 3;
        chkA3.Text = "A3";
        chkA3.TextAlign = ContentAlignment.MiddleCenter;
        chkA3.UseVisualStyleBackColor = true;
        chkA3.CheckedChanged += Seat_CheckedChanged;
        //
        // chkA4
        //
        chkA4.Appearance = Appearance.Button;
        chkA4.FlatStyle = FlatStyle.Flat;
        chkA4.Location = new Point(293, 86);
        chkA4.Name = "chkA4";
        chkA4.Size = new Size(76, 48);
        chkA4.TabIndex = 4;
        chkA4.Text = "A4";
        chkA4.TextAlign = ContentAlignment.MiddleCenter;
        chkA4.UseVisualStyleBackColor = true;
        chkA4.CheckedChanged += Seat_CheckedChanged;
        //
        // chkA5
        //
        chkA5.Appearance = Appearance.Button;
        chkA5.FlatStyle = FlatStyle.Flat;
        chkA5.Location = new Point(383, 86);
        chkA5.Name = "chkA5";
        chkA5.Size = new Size(76, 48);
        chkA5.TabIndex = 5;
        chkA5.Text = "A5";
        chkA5.TextAlign = ContentAlignment.MiddleCenter;
        chkA5.UseVisualStyleBackColor = true;
        chkA5.CheckedChanged += Seat_CheckedChanged;
        //
        // chkB1
        //
        chkB1.Appearance = Appearance.Button;
        chkB1.FlatStyle = FlatStyle.Flat;
        chkB1.Location = new Point(23, 150);
        chkB1.Name = "chkB1";
        chkB1.Size = new Size(76, 48);
        chkB1.TabIndex = 6;
        chkB1.Text = "B1";
        chkB1.TextAlign = ContentAlignment.MiddleCenter;
        chkB1.UseVisualStyleBackColor = true;
        chkB1.CheckedChanged += Seat_CheckedChanged;
        //
        // chkB2
        //
        chkB2.Appearance = Appearance.Button;
        chkB2.FlatStyle = FlatStyle.Flat;
        chkB2.Location = new Point(113, 150);
        chkB2.Name = "chkB2";
        chkB2.Size = new Size(76, 48);
        chkB2.TabIndex = 7;
        chkB2.Text = "B2";
        chkB2.TextAlign = ContentAlignment.MiddleCenter;
        chkB2.UseVisualStyleBackColor = true;
        chkB2.CheckedChanged += Seat_CheckedChanged;
        //
        // chkB3
        //
        chkB3.Appearance = Appearance.Button;
        chkB3.FlatStyle = FlatStyle.Flat;
        chkB3.Location = new Point(203, 150);
        chkB3.Name = "chkB3";
        chkB3.Size = new Size(76, 48);
        chkB3.TabIndex = 8;
        chkB3.Text = "B3";
        chkB3.TextAlign = ContentAlignment.MiddleCenter;
        chkB3.UseVisualStyleBackColor = true;
        chkB3.CheckedChanged += Seat_CheckedChanged;
        //
        // chkB4
        //
        chkB4.Appearance = Appearance.Button;
        chkB4.FlatStyle = FlatStyle.Flat;
        chkB4.Location = new Point(293, 150);
        chkB4.Name = "chkB4";
        chkB4.Size = new Size(76, 48);
        chkB4.TabIndex = 9;
        chkB4.Text = "B4";
        chkB4.TextAlign = ContentAlignment.MiddleCenter;
        chkB4.UseVisualStyleBackColor = true;
        chkB4.CheckedChanged += Seat_CheckedChanged;
        //
        // chkB5
        //
        chkB5.Appearance = Appearance.Button;
        chkB5.FlatStyle = FlatStyle.Flat;
        chkB5.Location = new Point(383, 150);
        chkB5.Name = "chkB5";
        chkB5.Size = new Size(76, 48);
        chkB5.TabIndex = 10;
        chkB5.Text = "B5";
        chkB5.TextAlign = ContentAlignment.MiddleCenter;
        chkB5.UseVisualStyleBackColor = true;
        chkB5.CheckedChanged += Seat_CheckedChanged;
        //
        // chkC1
        //
        chkC1.Appearance = Appearance.Button;
        chkC1.FlatStyle = FlatStyle.Flat;
        chkC1.Location = new Point(23, 214);
        chkC1.Name = "chkC1";
        chkC1.Size = new Size(76, 48);
        chkC1.TabIndex = 11;
        chkC1.Text = "C1";
        chkC1.TextAlign = ContentAlignment.MiddleCenter;
        chkC1.UseVisualStyleBackColor = true;
        chkC1.CheckedChanged += Seat_CheckedChanged;
        //
        // chkC2
        //
        chkC2.Appearance = Appearance.Button;
        chkC2.FlatStyle = FlatStyle.Flat;
        chkC2.Location = new Point(113, 214);
        chkC2.Name = "chkC2";
        chkC2.Size = new Size(76, 48);
        chkC2.TabIndex = 12;
        chkC2.Text = "C2";
        chkC2.TextAlign = ContentAlignment.MiddleCenter;
        chkC2.UseVisualStyleBackColor = true;
        chkC2.CheckedChanged += Seat_CheckedChanged;
        //
        // chkC3
        //
        chkC3.Appearance = Appearance.Button;
        chkC3.FlatStyle = FlatStyle.Flat;
        chkC3.Location = new Point(203, 214);
        chkC3.Name = "chkC3";
        chkC3.Size = new Size(76, 48);
        chkC3.TabIndex = 13;
        chkC3.Text = "C3";
        chkC3.TextAlign = ContentAlignment.MiddleCenter;
        chkC3.UseVisualStyleBackColor = true;
        chkC3.CheckedChanged += Seat_CheckedChanged;
        //
        // chkC4
        //
        chkC4.Appearance = Appearance.Button;
        chkC4.FlatStyle = FlatStyle.Flat;
        chkC4.Location = new Point(293, 214);
        chkC4.Name = "chkC4";
        chkC4.Size = new Size(76, 48);
        chkC4.TabIndex = 14;
        chkC4.Text = "C4";
        chkC4.TextAlign = ContentAlignment.MiddleCenter;
        chkC4.UseVisualStyleBackColor = true;
        chkC4.CheckedChanged += Seat_CheckedChanged;
        //
        // chkC5
        //
        chkC5.Appearance = Appearance.Button;
        chkC5.FlatStyle = FlatStyle.Flat;
        chkC5.Location = new Point(383, 214);
        chkC5.Name = "chkC5";
        chkC5.Size = new Size(76, 48);
        chkC5.TabIndex = 15;
        chkC5.Text = "C5";
        chkC5.TextAlign = ContentAlignment.MiddleCenter;
        chkC5.UseVisualStyleBackColor = true;
        chkC5.CheckedChanged += Seat_CheckedChanged;
        //
        // lblGheDaChon
        //
        lblGheDaChon.AutoSize = true;
        lblGheDaChon.Location = new Point(23, 286);
        lblGheDaChon.Name = "lblGheDaChon";
        lblGheDaChon.Size = new Size(85, 17);
        lblGheDaChon.TabIndex = 16;
        lblGheDaChon.Text = "Ghế đã chọn:";
        //
        // txtGheDaChon
        //
        txtGheDaChon.Location = new Point(130, 283);
        txtGheDaChon.Name = "txtGheDaChon";
        txtGheDaChon.ReadOnly = true;
        txtGheDaChon.Size = new Size(329, 25);
        txtGheDaChon.TabIndex = 17;
        //
        // lblTongTien
        //
        lblTongTien.AutoSize = true;
        lblTongTien.Location = new Point(23, 324);
        lblTongTien.Name = "lblTongTien";
        lblTongTien.Size = new Size(67, 17);
        lblTongTien.TabIndex = 18;
        lblTongTien.Text = "Tổng tiền:";
        //
        // txtTongTien
        //
        txtTongTien.Location = new Point(130, 321);
        txtTongTien.Name = "txtTongTien";
        txtTongTien.ReadOnly = true;
        txtTongTien.Size = new Size(329, 25);
        txtTongTien.TabIndex = 19;
        //
        // grpGuiEmail
        //
        grpGuiEmail.Controls.Add(btnLamMoi);
        grpGuiEmail.Controls.Add(btnDatVe);
        grpGuiEmail.Controls.Add(lblLuuY);
        grpGuiEmail.Location = new Point(422, 406);
        grpGuiEmail.Name = "grpGuiEmail";
        grpGuiEmail.Size = new Size(482, 138);
        grpGuiEmail.TabIndex = 2;
        grpGuiEmail.TabStop = false;
        grpGuiEmail.Text = "Xác nhận && Gửi mail";
        //
        // lblLuuY
        //
        lblLuuY.AutoSize = true;
        lblLuuY.ForeColor = SystemColors.GrayText;
        lblLuuY.Location = new Point(23, 28);
        lblLuuY.Name = "lblLuuY";
        lblLuuY.Size = new Size(315, 17);
        lblLuuY.TabIndex = 0;
        lblLuuY.Text = "Lưu ý: Đặt nhiều ghế sẽ gửi chung 1 email xác nhận.";
        //
        // btnDatVe
        //
        btnDatVe.Location = new Point(23, 62);
        btnDatVe.Name = "btnDatVe";
        btnDatVe.Size = new Size(280, 44);
        btnDatVe.TabIndex = 1;
        btnDatVe.Text = "Đặt vé && Gửi mail";
        btnDatVe.UseVisualStyleBackColor = true;
        btnDatVe.Click += btnDatVe_Click;
        //
        // btnLamMoi
        //
        btnLamMoi.Location = new Point(319, 62);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(140, 44);
        btnLamMoi.TabIndex = 2;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = true;
        btnLamMoi.Click += btnLamMoi_Click;
        //
        // grpSmtp
        //
        grpSmtp.Controls.Add(txtAppPassword);
        grpSmtp.Controls.Add(lblAppPassword);
        grpSmtp.Controls.Add(txtSenderEmail);
        grpSmtp.Controls.Add(lblSenderEmail);
        grpSmtp.Location = new Point(16, 558);
        grpSmtp.Name = "grpSmtp";
        grpSmtp.Size = new Size(888, 64);
        grpSmtp.TabIndex = 3;
        grpSmtp.TabStop = false;
        grpSmtp.Text = "Tài khoản Gmail gửi xác nhận";
        //
        // lblSenderEmail
        //
        lblSenderEmail.AutoSize = true;
        lblSenderEmail.Location = new Point(18, 28);
        lblSenderEmail.Name = "lblSenderEmail";
        lblSenderEmail.Size = new Size(65, 17);
        lblSenderEmail.TabIndex = 0;
        lblSenderEmail.Text = "Email gửi:";
        //
        // txtSenderEmail
        //
        txtSenderEmail.Location = new Point(95, 25);
        txtSenderEmail.Name = "txtSenderEmail";
        txtSenderEmail.Size = new Size(320, 25);
        txtSenderEmail.TabIndex = 1;
        //
        // lblAppPassword
        //
        lblAppPassword.AutoSize = true;
        lblAppPassword.Location = new Point(442, 28);
        lblAppPassword.Name = "lblAppPassword";
        lblAppPassword.Size = new Size(92, 17);
        lblAppPassword.TabIndex = 2;
        lblAppPassword.Text = "App Password:";
        //
        // txtAppPassword
        //
        txtAppPassword.Location = new Point(546, 25);
        txtAppPassword.Name = "txtAppPassword";
        txtAppPassword.Size = new Size(324, 25);
        txtAppPassword.TabIndex = 3;
        txtAppPassword.UseSystemPasswordChar = true;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(920, 638);
        Controls.Add(grpSmtp);
        Controls.Add(grpGuiEmail);
        Controls.Add(grpChonGhe);
        Controls.Add(grpThongTin);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 4 - Quản lý phòng vé (v5)";
        FormClosed += Form1_FormClosed;
        grpThongTin.ResumeLayout(false);
        grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picPoster).EndInit();
        grpChonGhe.ResumeLayout(false);
        grpChonGhe.PerformLayout();
        grpGuiEmail.ResumeLayout(false);
        grpGuiEmail.PerformLayout();
        grpSmtp.ResumeLayout(false);
        grpSmtp.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpThongTin = null!;
    private Label lblHoTen = null!;
    private TextBox txtHoTen = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblPhim = null!;
    private ComboBox cboPhim = null!;
    private Label lblPhong = null!;
    private ComboBox cboPhongChieu = null!;
    private Label lblPoster = null!;
    private PictureBox picPoster = null!;
    private Button btnChonPoster = null!;
    private Label lblSlogan = null!;
    private TextBox txtSlogan = null!;
    private GroupBox grpChonGhe = null!;
    private Label lblManHinh = null!;
    private CheckBox chkA1 = null!;
    private CheckBox chkA2 = null!;
    private CheckBox chkA3 = null!;
    private CheckBox chkA4 = null!;
    private CheckBox chkA5 = null!;
    private CheckBox chkB1 = null!;
    private CheckBox chkB2 = null!;
    private CheckBox chkB3 = null!;
    private CheckBox chkB4 = null!;
    private CheckBox chkB5 = null!;
    private CheckBox chkC1 = null!;
    private CheckBox chkC2 = null!;
    private CheckBox chkC3 = null!;
    private CheckBox chkC4 = null!;
    private CheckBox chkC5 = null!;
    private Label lblGheDaChon = null!;
    private TextBox txtGheDaChon = null!;
    private Label lblTongTien = null!;
    private TextBox txtTongTien = null!;
    private GroupBox grpGuiEmail = null!;
    private Label lblLuuY = null!;
    private Button btnDatVe = null!;
    private Button btnLamMoi = null!;
    private GroupBox grpSmtp = null!;
    private Label lblSenderEmail = null!;
    private TextBox txtSenderEmail = null!;
    private Label lblAppPassword = null!;
    private TextBox txtAppPassword = null!;
}
