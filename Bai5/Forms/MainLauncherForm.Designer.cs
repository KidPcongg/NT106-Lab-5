namespace Bai5.Forms
{
    partial class MainLauncherForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpOptions;
        private System.Windows.Forms.Button btnOpenClient;
        private System.Windows.Forms.Button btnStartServer;
        private System.Windows.Forms.CheckBox chkAutoServer;
        private System.Windows.Forms.Label lblApiUrl;
        private System.Windows.Forms.TextBox txtApiUrl;
        private System.Windows.Forms.Label lblNote;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtApiUrl = new System.Windows.Forms.TextBox();
            this.lblApiUrl = new System.Windows.Forms.Label();
            this.chkAutoServer = new System.Windows.Forms.CheckBox();
            this.btnStartServer = new System.Windows.Forms.Button();
            this.btnOpenClient = new System.Windows.Forms.Button();
            this.grpOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTitle.Location = new System.Drawing.Point(35, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Hôm nay ăn gì? v5";
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.lblNote);
            this.grpOptions.Controls.Add(this.txtApiUrl);
            this.grpOptions.Controls.Add(this.lblApiUrl);
            this.grpOptions.Controls.Add(this.chkAutoServer);
            this.grpOptions.Controls.Add(this.btnStartServer);
            this.grpOptions.Controls.Add(this.btnOpenClient);
            this.grpOptions.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpOptions.Location = new System.Drawing.Point(35, 66);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(435, 230);
            this.grpOptions.TabIndex = 2;
            this.grpOptions.TabStop = false;
            this.grpOptions.Text = "Tùy chọn khởi chạy";
            // 
            // lblNote
            // 
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblNote.Location = new System.Drawing.Point(20, 195);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(395, 25);
            this.lblNote.TabIndex = 5;
            this.lblNote.Text = "* Tài khoản mẫu có sẵn: baonv / 123456 hoặc phatpt / 123456";
            // 
            // txtApiUrl
            // 
            this.txtApiUrl.Location = new System.Drawing.Point(125, 155);
            this.txtApiUrl.Name = "txtApiUrl";
            this.txtApiUrl.Size = new System.Drawing.Size(288, 24);
            this.txtApiUrl.TabIndex = 4;
            this.txtApiUrl.Text = "http://localhost:5000";
            // 
            // lblApiUrl
            // 
            this.lblApiUrl.AutoSize = true;
            this.lblApiUrl.Location = new System.Drawing.Point(20, 158);
            this.lblApiUrl.Name = "lblApiUrl";
            this.lblApiUrl.Size = new System.Drawing.Size(99, 17);
            this.lblApiUrl.TabIndex = 3;
            this.lblApiUrl.Text = "API Server URL:";
            // 
            // chkAutoServer
            // 
            this.chkAutoServer.AutoSize = true;
            this.chkAutoServer.Checked = true;
            this.chkAutoServer.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoServer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkAutoServer.Location = new System.Drawing.Point(23, 118);
            this.chkAutoServer.Name = "chkAutoServer";
            this.chkAutoServer.Size = new System.Drawing.Size(392, 19);
            this.chkAutoServer.TabIndex = 2;
            this.chkAutoServer.Text = "Tự động khởi động Local REST API Server ngầm khi mở ứng dụng Client";
            this.chkAutoServer.UseVisualStyleBackColor = true;
            // 
            // btnStartServer
            // 
            this.btnStartServer.BackColor = System.Drawing.Color.White;
            this.btnStartServer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartServer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartServer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartServer.ForeColor = System.Drawing.Color.Navy;
            this.btnStartServer.Location = new System.Drawing.Point(225, 35);
            this.btnStartServer.Name = "btnStartServer";
            this.btnStartServer.Size = new System.Drawing.Size(190, 65);
            this.btnStartServer.TabIndex = 1;
            this.btnStartServer.Text = "Quản Lý REST API Server\n(Xem Logs / Docs)";
            this.btnStartServer.UseVisualStyleBackColor = false;
            this.btnStartServer.Click += new System.EventHandler(this.btnStartServer_Click);
            // 
            // btnOpenClient
            // 
            this.btnOpenClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnOpenClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenClient.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOpenClient.ForeColor = System.Drawing.Color.Black;
            this.btnOpenClient.Location = new System.Drawing.Point(20, 35);
            this.btnOpenClient.Name = "btnOpenClient";
            this.btnOpenClient.Size = new System.Drawing.Size(190, 65);
            this.btnOpenClient.TabIndex = 0;
            this.btnOpenClient.Text = "Mở Client\n\"Hôm Nay Ăn Gì?\"";
            this.btnOpenClient.UseVisualStyleBackColor = false;
            this.btnOpenClient.Click += new System.EventHandler(this.btnOpenClient_Click);
            // 
            // MainLauncherForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(505, 320);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainLauncherForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hôm nay ăn gì? v5";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainLauncherForm_FormClosing);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
