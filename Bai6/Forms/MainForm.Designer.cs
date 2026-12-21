#nullable disable
namespace EmailClient.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpLogin = new GroupBox();
            btnLogout = new Button();
            btnRefresh = new Button();
            btnCompose = new Button();
            btnLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            grpSettings = new GroupBox();
            nudPageSize = new NumericUpDown();
            lblPageSize = new Label();
            nudSmtpPort = new NumericUpDown();
            lblSmtpPort = new Label();
            txtSmtpHost = new TextBox();
            lblSmtp = new Label();
            nudImapPort = new NumericUpDown();
            lblImapPort = new Label();
            txtImapHost = new TextBox();
            lblImap = new Label();
            lvMails = new ListView();
            colIndex = new ColumnHeader();
            colFrom = new ColumnHeader();
            colSubject = new ColumnHeader();
            colDate = new ColumnHeader();
            btnLoadMore = new Button();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            grpLogin.SuspendLayout();
            grpSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPageSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSmtpPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudImapPort).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // grpLogin
            //
            grpLogin.Controls.Add(btnLogout);
            grpLogin.Controls.Add(btnRefresh);
            grpLogin.Controls.Add(btnCompose);
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtEmail);
            grpLogin.Controls.Add(lblEmail);
            grpLogin.Location = new Point(12, 8);
            grpLogin.Name = "grpLogin";
            grpLogin.Size = new Size(380, 126);
            grpLogin.TabIndex = 0;
            grpLogin.TabStop = false;
            grpLogin.Text = "Đăng nhập";
            //
            // btnLogout
            //
            btnLogout.Location = new Point(254, 88);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 28);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Visible = false;
            btnLogout.Click += btnLogout_Click;
            //
            // btnRefresh
            //
            btnRefresh.Location = new Point(134, 88);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 28);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Visible = false;
            btnRefresh.Click += btnRefresh_Click;
            //
            // btnCompose
            //
            btnCompose.Location = new Point(14, 88);
            btnCompose.Name = "btnCompose";
            btnCompose.Size = new Size(110, 28);
            btnCompose.TabIndex = 5;
            btnCompose.Text = "Gửi mail";
            btnCompose.UseVisualStyleBackColor = true;
            btnCompose.Visible = false;
            btnCompose.Click += btnCompose_Click;
            //
            // btnLogin
            //
            btnLogin.Location = new Point(100, 88);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(130, 28);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            //
            // txtPassword
            //
            txtPassword.Location = new Point(100, 57);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "App Password (16 ký tự)";
            txtPassword.Size = new Size(264, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(14, 60);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Mật khẩu";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(100, 26);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "ten@gmail.com";
            txtEmail.Size = new Size(264, 23);
            txtEmail.TabIndex = 1;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(14, 29);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 15);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Tài khoản";
            //
            // grpSettings
            //
            grpSettings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSettings.Controls.Add(nudPageSize);
            grpSettings.Controls.Add(lblPageSize);
            grpSettings.Controls.Add(nudSmtpPort);
            grpSettings.Controls.Add(lblSmtpPort);
            grpSettings.Controls.Add(txtSmtpHost);
            grpSettings.Controls.Add(lblSmtp);
            grpSettings.Controls.Add(nudImapPort);
            grpSettings.Controls.Add(lblImapPort);
            grpSettings.Controls.Add(txtImapHost);
            grpSettings.Controls.Add(lblImap);
            grpSettings.Location = new Point(404, 8);
            grpSettings.Name = "grpSettings";
            grpSettings.Size = new Size(484, 126);
            grpSettings.TabIndex = 1;
            grpSettings.TabStop = false;
            grpSettings.Text = "Cài đặt";
            //
            // nudPageSize
            //
            nudPageSize.Location = new Point(130, 88);
            nudPageSize.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudPageSize.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPageSize.Name = "nudPageSize";
            nudPageSize.Size = new Size(100, 23);
            nudPageSize.TabIndex = 9;
            nudPageSize.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // lblPageSize
            //
            lblPageSize.AutoSize = true;
            lblPageSize.Location = new Point(14, 91);
            lblPageSize.Name = "lblPageSize";
            lblPageSize.Size = new Size(108, 15);
            lblPageSize.TabIndex = 8;
            lblPageSize.Text = "Số thư mỗi lần tải";
            //
            // nudSmtpPort
            //
            nudSmtpPort.Location = new Point(296, 57);
            nudSmtpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudSmtpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSmtpPort.Name = "nudSmtpPort";
            nudSmtpPort.Size = new Size(170, 23);
            nudSmtpPort.TabIndex = 7;
            nudSmtpPort.Value = new decimal(new int[] { 465, 0, 0, 0 });
            //
            // lblSmtpPort
            //
            lblSmtpPort.AutoSize = true;
            lblSmtpPort.Location = new Point(250, 60);
            lblSmtpPort.Name = "lblSmtpPort";
            lblSmtpPort.Size = new Size(29, 15);
            lblSmtpPort.TabIndex = 6;
            lblSmtpPort.Text = "Port";
            //
            // txtSmtpHost
            //
            txtSmtpHost.Location = new Point(296, 26);
            txtSmtpHost.Name = "txtSmtpHost";
            txtSmtpHost.Size = new Size(170, 23);
            txtSmtpHost.TabIndex = 5;
            txtSmtpHost.Text = "smtp.gmail.com";
            //
            // lblSmtp
            //
            lblSmtp.AutoSize = true;
            lblSmtp.Location = new Point(250, 29);
            lblSmtp.Name = "lblSmtp";
            lblSmtp.Size = new Size(36, 15);
            lblSmtp.TabIndex = 4;
            lblSmtp.Text = "SMTP";
            //
            // nudImapPort
            //
            nudImapPort.Location = new Point(60, 57);
            nudImapPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudImapPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudImapPort.Name = "nudImapPort";
            nudImapPort.Size = new Size(170, 23);
            nudImapPort.TabIndex = 3;
            nudImapPort.Value = new decimal(new int[] { 993, 0, 0, 0 });
            //
            // lblImapPort
            //
            lblImapPort.AutoSize = true;
            lblImapPort.Location = new Point(14, 60);
            lblImapPort.Name = "lblImapPort";
            lblImapPort.Size = new Size(29, 15);
            lblImapPort.TabIndex = 2;
            lblImapPort.Text = "Port";
            //
            // txtImapHost
            //
            txtImapHost.Location = new Point(60, 26);
            txtImapHost.Name = "txtImapHost";
            txtImapHost.Size = new Size(170, 23);
            txtImapHost.TabIndex = 1;
            txtImapHost.Text = "imap.gmail.com";
            //
            // lblImap
            //
            lblImap.AutoSize = true;
            lblImap.Location = new Point(14, 29);
            lblImap.Name = "lblImap";
            lblImap.Size = new Size(34, 15);
            lblImap.TabIndex = 0;
            lblImap.Text = "IMAP";
            //
            // lvMails
            //
            lvMails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvMails.Columns.AddRange(new ColumnHeader[] { colIndex, colFrom, colSubject, colDate });
            lvMails.FullRowSelect = true;
            lvMails.HideSelection = false;
            lvMails.Location = new Point(12, 142);
            lvMails.MultiSelect = false;
            lvMails.Name = "lvMails";
            lvMails.Size = new Size(876, 418);
            lvMails.TabIndex = 2;
            lvMails.UseCompatibleStateImageBehavior = false;
            lvMails.View = View.Details;
            lvMails.DoubleClick += lvMails_DoubleClick;
            lvMails.KeyDown += lvMails_KeyDown;
            //
            // colIndex
            //
            colIndex.Text = "#";
            colIndex.Width = 55;
            //
            // colFrom
            //
            colFrom.Text = "From";
            colFrom.Width = 260;
            //
            // colSubject
            //
            colSubject.Text = "Subject";
            colSubject.Width = 370;
            //
            // colDate
            //
            colDate.Text = "Datetime";
            colDate.Width = 165;
            //
            // btnLoadMore
            //
            btnLoadMore.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLoadMore.Location = new Point(12, 566);
            btnLoadMore.Name = "btnLoadMore";
            btnLoadMore.Size = new Size(200, 28);
            btnLoadMore.TabIndex = 3;
            btnLoadMore.Text = "Tải thêm thư cũ hơn";
            btnLoadMore.UseVisualStyleBackColor = true;
            btnLoadMore.Visible = false;
            btnLoadMore.Click += btnLoadMore_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 602);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(900, 22);
            statusStrip.TabIndex = 4;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(885, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Chưa đăng nhập";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // MainForm
            //
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 624);
            Controls.Add(statusStrip);
            Controls.Add(btnLoadMore);
            Controls.Add(lvMails);
            Controls.Add(grpSettings);
            Controls.Add(grpLogin);
            KeyPreview = true;
            MinimumSize = new Size(760, 480);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Email Client";
            FormClosed += MainForm_FormClosed;
            KeyDown += MainForm_KeyDown;
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            grpSettings.ResumeLayout(false);
            grpSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPageSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSmtpPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudImapPort).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpLogin;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnCompose;
        private Button btnRefresh;
        private Button btnLogout;
        private GroupBox grpSettings;
        private Label lblImap;
        private TextBox txtImapHost;
        private Label lblImapPort;
        private NumericUpDown nudImapPort;
        private Label lblSmtp;
        private TextBox txtSmtpHost;
        private Label lblSmtpPort;
        private NumericUpDown nudSmtpPort;
        private Label lblPageSize;
        private NumericUpDown nudPageSize;
        private ListView lvMails;
        private ColumnHeader colIndex;
        private ColumnHeader colFrom;
        private ColumnHeader colSubject;
        private ColumnHeader colDate;
        private Button btnLoadMore;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
    }
}
