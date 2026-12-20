namespace Bai5.Forms
{
    partial class EmailContributionForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabImap;
        private System.Windows.Forms.TabPage tabSmtp;

        // IMAP Controls
        private System.Windows.Forms.Label lblImapEmail;
        private System.Windows.Forms.TextBox txtImapEmail;
        private System.Windows.Forms.Label lblImapPassword;
        private System.Windows.Forms.TextBox txtImapPassword;
        private System.Windows.Forms.CheckBox chkShowImapPass;
        private System.Windows.Forms.Label lblSubjectFilter;
        private System.Windows.Forms.TextBox txtSubjectFilter;
        private System.Windows.Forms.CheckBox chkMarkAsRead;
        private System.Windows.Forms.CheckBox chkRememberConfig;
        private System.Windows.Forms.Button btnSyncEmail;
        private System.Windows.Forms.Label lblSyncLog;
        private System.Windows.Forms.TextBox txtSyncLog;

        // SMTP Controls (Email_Server format)
        private System.Windows.Forms.Label lblSmtpHost;
        private System.Windows.Forms.TextBox txtSmtpHost;
        private System.Windows.Forms.Label lblSmtpPort;
        private System.Windows.Forms.ComboBox cboSmtpPort;
        private System.Windows.Forms.Label lblSmtpEmail;
        private System.Windows.Forms.TextBox txtSmtpEmail;
        private System.Windows.Forms.Label lblSenderName;
        private System.Windows.Forms.TextBox txtSenderName;
        private System.Windows.Forms.Label lblSenderNameHint;
        private System.Windows.Forms.Label lblSmtpPassword;
        private System.Windows.Forms.TextBox txtSmtpPassword;
        private System.Windows.Forms.CheckBox chkShowSmtpPass;
        private System.Windows.Forms.Label lblRecipientEmail;
        private System.Windows.Forms.TextBox txtRecipientEmail;
        private System.Windows.Forms.Label lblSendSubject;
        private System.Windows.Forms.TextBox txtSendSubject;
        private System.Windows.Forms.Label lblSendBody;
        private System.Windows.Forms.TextBox txtSendBody;
        private System.Windows.Forms.Button btnAddAttachment;
        private System.Windows.Forms.Button btnSendEmail;
        private System.Windows.Forms.Label lblSendStatus;
        private System.Windows.Forms.Label lblProtocolLog;
        private System.Windows.Forms.TextBox txtProtocolLog;

        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabImap = new System.Windows.Forms.TabPage();
            this.txtSyncLog = new System.Windows.Forms.TextBox();
            this.lblSyncLog = new System.Windows.Forms.Label();
            this.btnSyncEmail = new System.Windows.Forms.Button();
            this.chkRememberConfig = new System.Windows.Forms.CheckBox();
            this.chkMarkAsRead = new System.Windows.Forms.CheckBox();
            this.txtSubjectFilter = new System.Windows.Forms.TextBox();
            this.lblSubjectFilter = new System.Windows.Forms.Label();
            this.chkShowImapPass = new System.Windows.Forms.CheckBox();
            this.txtImapPassword = new System.Windows.Forms.TextBox();
            this.lblImapPassword = new System.Windows.Forms.Label();
            this.txtImapEmail = new System.Windows.Forms.TextBox();
            this.lblImapEmail = new System.Windows.Forms.Label();
            this.tabSmtp = new System.Windows.Forms.TabPage();
            this.txtProtocolLog = new System.Windows.Forms.TextBox();
            this.lblProtocolLog = new System.Windows.Forms.Label();
            this.lblSendStatus = new System.Windows.Forms.Label();
            this.btnSendEmail = new System.Windows.Forms.Button();
            this.btnAddAttachment = new System.Windows.Forms.Button();
            this.txtSendBody = new System.Windows.Forms.TextBox();
            this.lblSendBody = new System.Windows.Forms.Label();
            this.txtSendSubject = new System.Windows.Forms.TextBox();
            this.lblSendSubject = new System.Windows.Forms.Label();
            this.txtRecipientEmail = new System.Windows.Forms.TextBox();
            this.lblRecipientEmail = new System.Windows.Forms.Label();
            this.chkShowSmtpPass = new System.Windows.Forms.CheckBox();
            this.txtSmtpPassword = new System.Windows.Forms.TextBox();
            this.lblSmtpPassword = new System.Windows.Forms.Label();
            this.lblSenderNameHint = new System.Windows.Forms.Label();
            this.txtSenderName = new System.Windows.Forms.TextBox();
            this.lblSenderName = new System.Windows.Forms.Label();
            this.txtSmtpEmail = new System.Windows.Forms.TextBox();
            this.lblSmtpEmail = new System.Windows.Forms.Label();
            this.cboSmtpPort = new System.Windows.Forms.ComboBox();
            this.lblSmtpPort = new System.Windows.Forms.Label();
            this.txtSmtpHost = new System.Windows.Forms.TextBox();
            this.lblSmtpHost = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabMain.SuspendLayout();
            this.tabImap.SuspendLayout();
            this.tabSmtp.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabMain.Controls.Add(this.tabImap);
            this.tabMain.Controls.Add(this.tabSmtp);
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabMain.Location = new System.Drawing.Point(12, 12);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(656, 622);
            this.tabMain.TabIndex = 0;
            // 
            // tabImap
            // 
            this.tabImap.BackColor = System.Drawing.Color.White;
            this.tabImap.Controls.Add(this.txtSyncLog);
            this.tabImap.Controls.Add(this.lblSyncLog);
            this.tabImap.Controls.Add(this.btnSyncEmail);
            this.tabImap.Controls.Add(this.chkRememberConfig);
            this.tabImap.Controls.Add(this.chkMarkAsRead);
            this.tabImap.Controls.Add(this.txtSubjectFilter);
            this.tabImap.Controls.Add(this.lblSubjectFilter);
            this.tabImap.Controls.Add(this.chkShowImapPass);
            this.tabImap.Controls.Add(this.txtImapPassword);
            this.tabImap.Controls.Add(this.lblImapPassword);
            this.tabImap.Controls.Add(this.txtImapEmail);
            this.tabImap.Controls.Add(this.lblImapEmail);
            this.tabImap.Location = new System.Drawing.Point(4, 25);
            this.tabImap.Name = "tabImap";
            this.tabImap.Padding = new System.Windows.Forms.Padding(10);
            this.tabImap.Size = new System.Drawing.Size(648, 593);
            this.tabImap.TabIndex = 0;
            this.tabImap.Text = "Tải đóng góp (IMAP)";
            // 
            // lblImapEmail
            // 
            this.lblImapEmail.AutoSize = true;
            this.lblImapEmail.Location = new System.Drawing.Point(16, 20);
            this.lblImapEmail.Name = "lblImapEmail";
            this.lblImapEmail.Size = new System.Drawing.Size(79, 17);
            this.lblImapEmail.TabIndex = 5;
            this.lblImapEmail.Text = "Email nhận:";
            // 
            // txtImapEmail
            // 
            this.txtImapEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtImapEmail.Location = new System.Drawing.Point(130, 17);
            this.txtImapEmail.Name = "txtImapEmail";
            this.txtImapEmail.Size = new System.Drawing.Size(495, 24);
            this.txtImapEmail.TabIndex = 6;
            // 
            // lblImapPassword
            // 
            this.lblImapPassword.AutoSize = true;
            this.lblImapPassword.Location = new System.Drawing.Point(16, 56);
            this.lblImapPassword.Name = "lblImapPassword";
            this.lblImapPassword.Size = new System.Drawing.Size(96, 17);
            this.lblImapPassword.TabIndex = 7;
            this.lblImapPassword.Text = "App Password:";
            // 
            // txtImapPassword
            // 
            this.txtImapPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtImapPassword.Location = new System.Drawing.Point(130, 53);
            this.txtImapPassword.Name = "txtImapPassword";
            this.txtImapPassword.Size = new System.Drawing.Size(420, 24);
            this.txtImapPassword.TabIndex = 8;
            this.txtImapPassword.UseSystemPasswordChar = true;
            // 
            // chkShowImapPass
            // 
            this.chkShowImapPass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowImapPass.AutoSize = true;
            this.chkShowImapPass.Location = new System.Drawing.Point(562, 55);
            this.chkShowImapPass.Name = "chkShowImapPass";
            this.chkShowImapPass.Size = new System.Drawing.Size(55, 21);
            this.chkShowImapPass.TabIndex = 9;
            this.chkShowImapPass.Text = "Hiện";
            this.chkShowImapPass.UseVisualStyleBackColor = true;
            this.chkShowImapPass.CheckedChanged += new System.EventHandler(this.chkShowImapPass_CheckedChanged);
            // 
            // lblSubjectFilter
            // 
            this.lblSubjectFilter.AutoSize = true;
            this.lblSubjectFilter.Location = new System.Drawing.Point(16, 92);
            this.lblSubjectFilter.Name = "lblSubjectFilter";
            this.lblSubjectFilter.Size = new System.Drawing.Size(78, 17);
            this.lblSubjectFilter.TabIndex = 10;
            this.lblSubjectFilter.Text = "Tiêu đề lọc:";
            // 
            // txtSubjectFilter
            // 
            this.txtSubjectFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSubjectFilter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSubjectFilter.Location = new System.Drawing.Point(130, 89);
            this.txtSubjectFilter.Name = "txtSubjectFilter";
            this.txtSubjectFilter.ReadOnly = true;
            this.txtSubjectFilter.Size = new System.Drawing.Size(495, 24);
            this.txtSubjectFilter.TabIndex = 11;
            this.txtSubjectFilter.TabStop = false;
            this.txtSubjectFilter.Text = "Đóng góp món ăn";
            // 
            // chkMarkAsRead
            // 
            this.chkMarkAsRead.AutoSize = true;
            this.chkMarkAsRead.Checked = true;
            this.chkMarkAsRead.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMarkAsRead.Location = new System.Drawing.Point(130, 124);
            this.chkMarkAsRead.Name = "chkMarkAsRead";
            this.chkMarkAsRead.Size = new System.Drawing.Size(214, 21);
            this.chkMarkAsRead.TabIndex = 12;
            this.chkMarkAsRead.Text = "Đánh dấu đã đọc sau khi tải về";
            this.chkMarkAsRead.UseVisualStyleBackColor = true;
            // 
            // chkRememberConfig
            // 
            this.chkRememberConfig.AutoSize = true;
            this.chkRememberConfig.Checked = true;
            this.chkRememberConfig.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRememberConfig.Location = new System.Drawing.Point(375, 124);
            this.chkRememberConfig.Name = "chkRememberConfig";
            this.chkRememberConfig.Size = new System.Drawing.Size(134, 21);
            this.chkRememberConfig.TabIndex = 13;
            this.chkRememberConfig.Text = "Nhớ cấu hình này";
            this.chkRememberConfig.UseVisualStyleBackColor = true;
            // 
            // btnSyncEmail
            // 
            this.btnSyncEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSyncEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnSyncEmail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSyncEmail.FlatAppearance.BorderSize = 0;
            this.btnSyncEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSyncEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSyncEmail.ForeColor = System.Drawing.Color.White;
            this.btnSyncEmail.Location = new System.Drawing.Point(130, 156);
            this.btnSyncEmail.Name = "btnSyncEmail";
            this.btnSyncEmail.Size = new System.Drawing.Size(495, 36);
            this.btnSyncEmail.TabIndex = 14;
            this.btnSyncEmail.Text = "Tải đóng góp từ Email";
            this.btnSyncEmail.UseVisualStyleBackColor = false;
            this.btnSyncEmail.Click += new System.EventHandler(this.btnSyncEmail_Click);
            // 
            // lblSyncLog
            // 
            this.lblSyncLog.AutoSize = true;
            this.lblSyncLog.Location = new System.Drawing.Point(16, 202);
            this.lblSyncLog.Name = "lblSyncLog";
            this.lblSyncLog.Size = new System.Drawing.Size(112, 17);
            this.lblSyncLog.TabIndex = 15;
            this.lblSyncLog.Text = "Kết quả đồng bộ:";
            // 
            // txtSyncLog
            // 
            this.txtSyncLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSyncLog.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSyncLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtSyncLog.Location = new System.Drawing.Point(19, 224);
            this.txtSyncLog.Multiline = true;
            this.txtSyncLog.Name = "txtSyncLog";
            this.txtSyncLog.ReadOnly = true;
            this.txtSyncLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSyncLog.Size = new System.Drawing.Size(606, 352);
            this.txtSyncLog.TabIndex = 16;
            // 
            // tabSmtp
            // 
            this.tabSmtp.BackColor = System.Drawing.Color.White;
            this.tabSmtp.Controls.Add(this.txtProtocolLog);
            this.tabSmtp.Controls.Add(this.lblProtocolLog);
            this.tabSmtp.Controls.Add(this.lblSendStatus);
            this.tabSmtp.Controls.Add(this.btnSendEmail);
            this.tabSmtp.Controls.Add(this.btnAddAttachment);
            this.tabSmtp.Controls.Add(this.txtSendBody);
            this.tabSmtp.Controls.Add(this.lblSendBody);
            this.tabSmtp.Controls.Add(this.txtSendSubject);
            this.tabSmtp.Controls.Add(this.lblSendSubject);
            this.tabSmtp.Controls.Add(this.txtRecipientEmail);
            this.tabSmtp.Controls.Add(this.lblRecipientEmail);
            this.tabSmtp.Controls.Add(this.chkShowSmtpPass);
            this.tabSmtp.Controls.Add(this.txtSmtpPassword);
            this.tabSmtp.Controls.Add(this.lblSmtpPassword);
            this.tabSmtp.Controls.Add(this.lblSenderNameHint);
            this.tabSmtp.Controls.Add(this.txtSenderName);
            this.tabSmtp.Controls.Add(this.lblSenderName);
            this.tabSmtp.Controls.Add(this.txtSmtpEmail);
            this.tabSmtp.Controls.Add(this.lblSmtpEmail);
            this.tabSmtp.Controls.Add(this.cboSmtpPort);
            this.tabSmtp.Controls.Add(this.lblSmtpPort);
            this.tabSmtp.Controls.Add(this.txtSmtpHost);
            this.tabSmtp.Controls.Add(this.lblSmtpHost);
            this.tabSmtp.Location = new System.Drawing.Point(4, 25);
            this.tabSmtp.Name = "tabSmtp";
            this.tabSmtp.Padding = new System.Windows.Forms.Padding(10);
            this.tabSmtp.Size = new System.Drawing.Size(648, 593);
            this.tabSmtp.TabIndex = 1;
            this.tabSmtp.Text = "Gửi đóng góp (SMTP)";
            // 
            // lblSmtpHost
            // 
            this.lblSmtpHost.AutoSize = true;
            this.lblSmtpHost.Location = new System.Drawing.Point(16, 16);
            this.lblSmtpHost.Name = "lblSmtpHost";
            this.lblSmtpHost.Size = new System.Drawing.Size(80, 17);
            this.lblSmtpHost.TabIndex = 0;
            this.lblSmtpHost.Text = "SMTP Host:";
            // 
            // txtSmtpHost
            // 
            this.txtSmtpHost.Location = new System.Drawing.Point(130, 13);
            this.txtSmtpHost.Name = "txtSmtpHost";
            this.txtSmtpHost.Size = new System.Drawing.Size(260, 24);
            this.txtSmtpHost.TabIndex = 1;
            this.txtSmtpHost.Text = "smtp.gmail.com";
            // 
            // lblSmtpPort
            // 
            this.lblSmtpPort.AutoSize = true;
            this.lblSmtpPort.Location = new System.Drawing.Point(404, 16);
            this.lblSmtpPort.Name = "lblSmtpPort";
            this.lblSmtpPort.Size = new System.Drawing.Size(70, 17);
            this.lblSmtpPort.TabIndex = 2;
            this.lblSmtpPort.Text = "Cổng/TLS:";
            // 
            // cboSmtpPort
            // 
            this.cboSmtpPort.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSmtpPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSmtpPort.FormattingEnabled = true;
            this.cboSmtpPort.Items.AddRange(new object[] {
            "587 (STARTTLS)",
            "465 (SSL/TLS)"});
            this.cboSmtpPort.Location = new System.Drawing.Point(480, 12);
            this.cboSmtpPort.Name = "cboSmtpPort";
            this.cboSmtpPort.Size = new System.Drawing.Size(145, 24);
            this.cboSmtpPort.TabIndex = 3;
            // 
            // lblSmtpEmail
            // 
            this.lblSmtpEmail.AutoSize = true;
            this.lblSmtpEmail.Location = new System.Drawing.Point(16, 48);
            this.lblSmtpEmail.Name = "lblSmtpEmail";
            this.lblSmtpEmail.Size = new System.Drawing.Size(72, 17);
            this.lblSmtpEmail.TabIndex = 4;
            this.lblSmtpEmail.Text = "Email gửi:";
            // 
            // txtSmtpEmail
            // 
            this.txtSmtpEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSmtpEmail.Location = new System.Drawing.Point(130, 45);
            this.txtSmtpEmail.Name = "txtSmtpEmail";
            this.txtSmtpEmail.Size = new System.Drawing.Size(495, 24);
            this.txtSmtpEmail.TabIndex = 5;
            // 
            // lblSenderName
            // 
            this.lblSenderName.AutoSize = true;
            this.lblSenderName.Location = new System.Drawing.Point(16, 80);
            this.lblSenderName.Name = "lblSenderName";
            this.lblSenderName.Size = new System.Drawing.Size(96, 17);
            this.lblSenderName.TabIndex = 6;
            this.lblSenderName.Text = "Tên người gửi:";
            // 
            // txtSenderName
            // 
            this.txtSenderName.Location = new System.Drawing.Point(130, 77);
            this.txtSenderName.Name = "txtSenderName";
            this.txtSenderName.Size = new System.Drawing.Size(260, 24);
            this.txtSenderName.TabIndex = 7;
            // 
            // lblSenderNameHint
            // 
            this.lblSenderNameHint.AutoSize = true;
            this.lblSenderNameHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblSenderNameHint.ForeColor = System.Drawing.Color.Gray;
            this.lblSenderNameHint.Location = new System.Drawing.Point(398, 81);
            this.lblSenderNameHint.Name = "lblSenderNameHint";
            this.lblSenderNameHint.Size = new System.Drawing.Size(176, 15);
            this.lblSenderNameHint.TabIndex = 8;
            this.lblSenderNameHint.Text = "(Trống -> \"Người ẩn danh\")";
            // 
            // lblSmtpPassword
            // 
            this.lblSmtpPassword.AutoSize = true;
            this.lblSmtpPassword.Location = new System.Drawing.Point(16, 112);
            this.lblSmtpPassword.Name = "lblSmtpPassword";
            this.lblSmtpPassword.Size = new System.Drawing.Size(96, 17);
            this.lblSmtpPassword.TabIndex = 9;
            this.lblSmtpPassword.Text = "App Password:";
            // 
            // txtSmtpPassword
            // 
            this.txtSmtpPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSmtpPassword.Location = new System.Drawing.Point(130, 109);
            this.txtSmtpPassword.Name = "txtSmtpPassword";
            this.txtSmtpPassword.Size = new System.Drawing.Size(420, 24);
            this.txtSmtpPassword.TabIndex = 10;
            this.txtSmtpPassword.UseSystemPasswordChar = true;
            // 
            // chkShowSmtpPass
            // 
            this.chkShowSmtpPass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowSmtpPass.AutoSize = true;
            this.chkShowSmtpPass.Location = new System.Drawing.Point(562, 111);
            this.chkShowSmtpPass.Name = "chkShowSmtpPass";
            this.chkShowSmtpPass.Size = new System.Drawing.Size(55, 21);
            this.chkShowSmtpPass.TabIndex = 11;
            this.chkShowSmtpPass.Text = "Hiện";
            this.chkShowSmtpPass.UseVisualStyleBackColor = true;
            this.chkShowSmtpPass.CheckedChanged += new System.EventHandler(this.chkShowSmtpPass_CheckedChanged);
            // 
            // lblRecipientEmail
            // 
            this.lblRecipientEmail.AutoSize = true;
            this.lblRecipientEmail.Location = new System.Drawing.Point(16, 144);
            this.lblRecipientEmail.Name = "lblRecipientEmail";
            this.lblRecipientEmail.Size = new System.Drawing.Size(80, 17);
            this.lblRecipientEmail.TabIndex = 12;
            this.lblRecipientEmail.Text = "Người nhận:";
            // 
            // txtRecipientEmail
            // 
            this.txtRecipientEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecipientEmail.Location = new System.Drawing.Point(130, 141);
            this.txtRecipientEmail.Name = "txtRecipientEmail";
            this.txtRecipientEmail.PlaceholderText = "email1@gmail.com, email2@gmail.com";
            this.txtRecipientEmail.Size = new System.Drawing.Size(495, 24);
            this.txtRecipientEmail.TabIndex = 13;
            // 
            // lblSendSubject
            // 
            this.lblSendSubject.AutoSize = true;
            this.lblSendSubject.Location = new System.Drawing.Point(16, 176);
            this.lblSendSubject.Name = "lblSendSubject";
            this.lblSendSubject.Size = new System.Drawing.Size(58, 17);
            this.lblSendSubject.TabIndex = 14;
            this.lblSendSubject.Text = "Tiêu đề:";
            // 
            // txtSendSubject
            // 
            this.txtSendSubject.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSendSubject.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSendSubject.Location = new System.Drawing.Point(130, 173);
            this.txtSendSubject.Name = "txtSendSubject";
            this.txtSendSubject.ReadOnly = true;
            this.txtSendSubject.Size = new System.Drawing.Size(495, 24);
            this.txtSendSubject.TabIndex = 15;
            this.txtSendSubject.TabStop = false;
            this.txtSendSubject.Text = "Đóng góp món ăn";
            // 
            // lblSendBody
            // 
            this.lblSendBody.AutoSize = true;
            this.lblSendBody.Location = new System.Drawing.Point(16, 208);
            this.lblSendBody.Name = "lblSendBody";
            this.lblSendBody.Size = new System.Drawing.Size(215, 17);
            this.lblSendBody.TabIndex = 16;
            this.lblSendBody.Text = "Mô tả (<Món ăn>;<Hình ảnh>):";
            // 
            // btnAddAttachment
            // 
            this.btnAddAttachment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddAttachment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddAttachment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAttachment.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnAddAttachment.Location = new System.Drawing.Point(510, 203);
            this.btnAddAttachment.Name = "btnAddAttachment";
            this.btnAddAttachment.Size = new System.Drawing.Size(115, 25);
            this.btnAddAttachment.TabIndex = 17;
            this.btnAddAttachment.Text = "Đính kèm tệp...";
            this.btnAddAttachment.UseVisualStyleBackColor = true;
            this.btnAddAttachment.Click += new System.EventHandler(this.btnAddAttachment_Click);
            // 
            // txtSendBody
            // 
            this.txtSendBody.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSendBody.Location = new System.Drawing.Point(19, 231);
            this.txtSendBody.Multiline = true;
            this.txtSendBody.Name = "txtSendBody";
            this.txtSendBody.PlaceholderText = "<Món ăn 1>;<Hình ảnh 1>";
            this.txtSendBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSendBody.Size = new System.Drawing.Size(606, 115);
            this.txtSendBody.TabIndex = 18;
            // 
            // btnSendEmail
            // 
            this.btnSendEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnSendEmail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendEmail.FlatAppearance.BorderSize = 0;
            this.btnSendEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSendEmail.ForeColor = System.Drawing.Color.White;
            this.btnSendEmail.Location = new System.Drawing.Point(19, 356);
            this.btnSendEmail.Name = "btnSendEmail";
            this.btnSendEmail.Size = new System.Drawing.Size(606, 34);
            this.btnSendEmail.TabIndex = 23;
            this.btnSendEmail.Text = "Gửi Email đóng góp";
            this.btnSendEmail.UseVisualStyleBackColor = false;
            this.btnSendEmail.Click += new System.EventHandler(this.btnSendEmail_Click);
            // 
            // lblSendStatus
            // 
            this.lblSendStatus.AutoSize = true;
            this.lblSendStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSendStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblSendStatus.Location = new System.Drawing.Point(16, 398);
            this.lblSendStatus.Name = "lblSendStatus";
            this.lblSendStatus.Size = new System.Drawing.Size(128, 15);
            this.lblSendStatus.TabIndex = 24;
            this.lblSendStatus.Text = "Trạng thái: Sẵn sàng.";
            // 
            // lblProtocolLog
            // 
            this.lblProtocolLog.AutoSize = true;
            this.lblProtocolLog.Location = new System.Drawing.Point(16, 420);
            this.lblProtocolLog.Name = "lblProtocolLog";
            this.lblProtocolLog.Size = new System.Drawing.Size(199, 17);
            this.lblProtocolLog.TabIndex = 25;
            this.lblProtocolLog.Text = "Nhật ký giao thức SMTP (Log):";
            // 
            // txtProtocolLog
            // 
            this.txtProtocolLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProtocolLog.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtProtocolLog.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtProtocolLog.Location = new System.Drawing.Point(19, 442);
            this.txtProtocolLog.Multiline = true;
            this.txtProtocolLog.Name = "txtProtocolLog";
            this.txtProtocolLog.ReadOnly = true;
            this.txtProtocolLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProtocolLog.Size = new System.Drawing.Size(606, 136);
            this.txtProtocolLog.TabIndex = 26;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClose.Location = new System.Drawing.Point(573, 642);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // EmailContributionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(680, 686);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(696, 650);
            this.Name = "EmailContributionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đóng góp món ăn qua Email";
            this.Load += new System.EventHandler(this.EmailContributionForm_Load);
            this.tabMain.ResumeLayout(false);
            this.tabImap.ResumeLayout(false);
            this.tabImap.PerformLayout();
            this.tabSmtp.ResumeLayout(false);
            this.tabSmtp.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
