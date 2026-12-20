namespace Bai5.Forms
{
    partial class ClientMainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnAnGiGio;
        private System.Windows.Forms.Button btnThemMonAn;
        private System.Windows.Forms.Button btnEmailSync;
        private System.Windows.Forms.RadioButton rdoAll;
        private System.Windows.Forms.RadioButton rdoMyDishes;
        private System.Windows.Forms.FlowLayoutPanel pnlDishes;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.LinkLabel lnkLogout;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.NumericUpDown numPage;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnPrevPage;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.Label lblPageSize;
        private System.Windows.Forms.ComboBox cboPageSize;
        private System.Windows.Forms.Label lblLoading;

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
            this.btnAnGiGio = new System.Windows.Forms.Button();
            this.btnThemMonAn = new System.Windows.Forms.Button();
            this.btnEmailSync = new System.Windows.Forms.Button();
            this.rdoAll = new System.Windows.Forms.RadioButton();
            this.rdoMyDishes = new System.Windows.Forms.RadioButton();
            this.pnlDishes = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLoading = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.cboPageSize = new System.Windows.Forms.ComboBox();
            this.lblPageSize = new System.Windows.Forms.Label();
            this.btnNextPage = new System.Windows.Forms.Button();
            this.btnPrevPage = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.numPage = new System.Windows.Forms.NumericUpDown();
            this.lblPage = new System.Windows.Forms.Label();
            this.lnkLogout = new System.Windows.Forms.LinkLabel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlDishes.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(232, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "HÔM NAY ĂN GÌ?";
            // 
            // btnAnGiGio
            // 
            this.btnAnGiGio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnGiGio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnAnGiGio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnGiGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnGiGio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnGiGio.Location = new System.Drawing.Point(265, 12);
            this.btnAnGiGio.Name = "btnAnGiGio";
            this.btnAnGiGio.Size = new System.Drawing.Size(120, 34);
            this.btnAnGiGio.TabIndex = 1;
            this.btnAnGiGio.Text = "Ăn gì giờ?";
            this.btnAnGiGio.UseVisualStyleBackColor = false;
            this.btnAnGiGio.Click += new System.EventHandler(this.btnAnGiGio_Click);
            // 
            // btnThemMonAn
            // 
            this.btnThemMonAn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemMonAn.BackColor = System.Drawing.Color.White;
            this.btnThemMonAn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemMonAn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMonAn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemMonAn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnThemMonAn.Location = new System.Drawing.Point(392, 12);
            this.btnThemMonAn.Name = "btnThemMonAn";
            this.btnThemMonAn.Size = new System.Drawing.Size(120, 34);
            this.btnThemMonAn.TabIndex = 2;
            this.btnThemMonAn.Text = "Thêm món ăn";
            this.btnThemMonAn.UseVisualStyleBackColor = false;
            this.btnThemMonAn.Click += new System.EventHandler(this.btnThemMonAn_Click);
            // 
            // btnEmailSync
            // 
            this.btnEmailSync.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEmailSync.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnEmailSync.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmailSync.FlatAppearance.BorderSize = 0;
            this.btnEmailSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmailSync.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEmailSync.ForeColor = System.Drawing.Color.White;
            this.btnEmailSync.Location = new System.Drawing.Point(519, 12);
            this.btnEmailSync.Name = "btnEmailSync";
            this.btnEmailSync.Size = new System.Drawing.Size(129, 34);
            this.btnEmailSync.TabIndex = 6;
            this.btnEmailSync.Text = "Đóng góp Email";
            this.btnEmailSync.UseVisualStyleBackColor = false;
            this.btnEmailSync.Click += new System.EventHandler(this.btnEmailSync_Click);
            // 
            // rdoAll
            // 
            this.rdoAll.AutoSize = true;
            this.rdoAll.Checked = true;
            this.rdoAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.rdoAll.Location = new System.Drawing.Point(18, 52);
            this.rdoAll.Name = "rdoAll";
            this.rdoAll.Size = new System.Drawing.Size(43, 21);
            this.rdoAll.TabIndex = 3;
            this.rdoAll.TabStop = true;
            this.rdoAll.Text = "All";
            this.rdoAll.UseVisualStyleBackColor = true;
            this.rdoAll.CheckedChanged += new System.EventHandler(this.rdoAll_CheckedChanged);
            // 
            // rdoMyDishes
            // 
            this.rdoMyDishes.AutoSize = true;
            this.rdoMyDishes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.rdoMyDishes.Location = new System.Drawing.Point(75, 52);
            this.rdoMyDishes.Name = "rdoMyDishes";
            this.rdoMyDishes.Size = new System.Drawing.Size(107, 21);
            this.rdoMyDishes.TabIndex = 4;
            this.rdoMyDishes.Text = "Tôi đóng góp";
            this.rdoMyDishes.UseVisualStyleBackColor = true;
            this.rdoMyDishes.CheckedChanged += new System.EventHandler(this.rdoMyDishes_CheckedChanged);
            // 
            // pnlDishes
            // 
            this.pnlDishes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDishes.AutoScroll = true;
            this.pnlDishes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlDishes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDishes.Controls.Add(this.lblLoading);
            this.pnlDishes.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlDishes.Location = new System.Drawing.Point(12, 78);
            this.pnlDishes.Name = "pnlDishes";
            this.pnlDishes.Padding = new System.Windows.Forms.Padding(4);
            this.pnlDishes.Size = new System.Drawing.Size(636, 520);
            this.pnlDishes.TabIndex = 5;
            this.pnlDishes.WrapContents = false;
            // 
            // lblLoading
            // 
            this.lblLoading.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblLoading.ForeColor = System.Drawing.Color.Gray;
            this.lblLoading.Location = new System.Drawing.Point(7, 4);
            this.lblLoading.Name = "lblLoading";
            this.lblLoading.Size = new System.Drawing.Size(480, 50);
            this.lblLoading.TabIndex = 0;
            this.lblLoading.Text = "Đang tải dữ liệu từ API...";
            this.lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFooter.Controls.Add(this.cboPageSize);
            this.pnlFooter.Controls.Add(this.lblPageSize);
            this.pnlFooter.Controls.Add(this.btnNextPage);
            this.pnlFooter.Controls.Add(this.btnPrevPage);
            this.pnlFooter.Controls.Add(this.lblPageInfo);
            this.pnlFooter.Controls.Add(this.numPage);
            this.pnlFooter.Controls.Add(this.lblPage);
            this.pnlFooter.Controls.Add(this.lnkLogout);
            this.pnlFooter.Controls.Add(this.lblWelcome);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 606);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(530, 42);
            this.pnlFooter.TabIndex = 6;
            // 
            // cboPageSize
            // 
            this.cboPageSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPageSize.FormattingEnabled = true;
            this.cboPageSize.Items.AddRange(new object[] {
            "5",
            "10",
            "20"});
            this.cboPageSize.Location = new System.Drawing.Point(468, 9);
            this.cboPageSize.Name = "cboPageSize";
            this.cboPageSize.Size = new System.Drawing.Size(50, 23);
            this.cboPageSize.TabIndex = 8;
            this.cboPageSize.SelectedIndexChanged += new System.EventHandler(this.cboPageSize_SelectedIndexChanged);
            // 
            // lblPageSize
            // 
            this.lblPageSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPageSize.AutoSize = true;
            this.lblPageSize.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPageSize.Location = new System.Drawing.Point(410, 13);
            this.lblPageSize.Name = "lblPageSize";
            this.lblPageSize.Size = new System.Drawing.Size(58, 15);
            this.lblPageSize.TabIndex = 7;
            this.lblPageSize.Text = "Page size:";
            // 
            // btnNextPage
            // 
            this.btnNextPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextPage.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnNextPage.Location = new System.Drawing.Point(375, 8);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(26, 25);
            this.btnNextPage.TabIndex = 6;
            this.btnNextPage.Text = ">";
            this.btnNextPage.UseVisualStyleBackColor = true;
            this.btnNextPage.Click += new System.EventHandler(this.btnNextPage_Click);
            // 
            // btnPrevPage
            // 
            this.btnPrevPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrevPage.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnPrevPage.Location = new System.Drawing.Point(265, 8);
            this.btnPrevPage.Name = "btnPrevPage";
            this.btnPrevPage.Size = new System.Drawing.Size(26, 25);
            this.btnPrevPage.TabIndex = 5;
            this.btnPrevPage.Text = "<";
            this.btnPrevPage.UseVisualStyleBackColor = true;
            this.btnPrevPage.Click += new System.EventHandler(this.btnPrevPage_Click);
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPageInfo.Location = new System.Drawing.Point(336, 13);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(26, 15);
            this.lblPageInfo.TabIndex = 4;
            this.lblPageInfo.Text = "/ 1";
            // 
            // numPage
            // 
            this.numPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.numPage.Location = new System.Drawing.Point(293, 9);
            this.numPage.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPage.Name = "numPage";
            this.numPage.Size = new System.Drawing.Size(40, 23);
            this.numPage.TabIndex = 3;
            this.numPage.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPage.ValueChanged += new System.EventHandler(this.numPage_ValueChanged);
            // 
            // lblPage
            // 
            this.lblPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPage.AutoSize = true;
            this.lblPage.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPage.Location = new System.Drawing.Point(230, 13);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(36, 15);
            this.lblPage.TabIndex = 2;
            this.lblPage.Text = "Page:";
            // 
            // lnkLogout
            // 
            this.lnkLogout.AutoSize = true;
            this.lnkLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lnkLogout.Location = new System.Drawing.Point(145, 13);
            this.lnkLogout.Name = "lnkLogout";
            this.lnkLogout.Size = new System.Drawing.Size(46, 15);
            this.lnkLogout.TabIndex = 1;
            this.lnkLogout.TabStop = true;
            this.lnkLogout.Text = "Logout";
            this.lnkLogout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLogout_LinkClicked);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblWelcome.Location = new System.Drawing.Point(12, 13);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(95, 15);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, baonv";
            // 
            // ClientMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(660, 648);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlDishes);
            this.Controls.Add(this.rdoMyDishes);
            this.Controls.Add(this.rdoAll);
            this.Controls.Add(this.btnEmailSync);
            this.Controls.Add(this.btnThemMonAn);
            this.Controls.Add(this.btnAnGiGio);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(676, 500);
            this.Name = "ClientMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hôm nay ăn gì?";
            this.Load += new System.EventHandler(this.ClientMainForm_Load);
            this.pnlDishes.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
