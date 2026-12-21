#nullable disable
namespace EmailClient.Forms
{
    partial class ReadMailForm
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
            webBody = new Microsoft.Web.WebView2.WinForms.WebView2();
            txtFallback = new TextBox();
            pnlAttachments = new Panel();
            btnSaveAll = new Button();
            btnSaveAttachment = new Button();
            lstAttachments = new ListBox();
            lblAttachments = new Label();
            pnlActions = new Panel();
            btnForward = new Button();
            btnReplyAll = new Button();
            btnReply = new Button();
            pnlHeader = new Panel();
            lblSubject = new Label();
            lblCc = new Label();
            lblCcCaption = new Label();
            lblDate = new Label();
            lblDateCaption = new Label();
            lblTo = new Label();
            lblToCaption = new Label();
            lblFrom = new Label();
            lblFromCaption = new Label();
            ((System.ComponentModel.ISupportInitialize)webBody).BeginInit();
            pnlAttachments.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // webBody
            //
            webBody.AllowExternalDrop = false;
            webBody.CreationProperties = null;
            webBody.DefaultBackgroundColor = Color.White;
            webBody.Dock = DockStyle.Fill;
            webBody.Location = new Point(0, 172);
            webBody.Name = "webBody";
            webBody.Size = new Size(820, 388);
            webBody.TabIndex = 3;
            webBody.ZoomFactor = 1D;
            //
            // txtFallback
            //
            txtFallback.BackColor = Color.White;
            txtFallback.Dock = DockStyle.Fill;
            txtFallback.Location = new Point(0, 172);
            txtFallback.Multiline = true;
            txtFallback.Name = "txtFallback";
            txtFallback.ReadOnly = true;
            txtFallback.ScrollBars = ScrollBars.Vertical;
            txtFallback.Size = new Size(820, 388);
            txtFallback.TabIndex = 4;
            txtFallback.Visible = false;
            //
            // pnlAttachments
            //
            pnlAttachments.Controls.Add(btnSaveAll);
            pnlAttachments.Controls.Add(btnSaveAttachment);
            pnlAttachments.Controls.Add(lstAttachments);
            pnlAttachments.Controls.Add(lblAttachments);
            pnlAttachments.Dock = DockStyle.Bottom;
            pnlAttachments.Location = new Point(0, 560);
            pnlAttachments.Name = "pnlAttachments";
            pnlAttachments.Size = new Size(820, 100);
            pnlAttachments.TabIndex = 2;
            //
            // btnSaveAll
            //
            btnSaveAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveAll.Location = new Point(692, 60);
            btnSaveAll.Name = "btnSaveAll";
            btnSaveAll.Size = new Size(116, 28);
            btnSaveAll.TabIndex = 3;
            btnSaveAll.Text = "Lưu tất cả...";
            btnSaveAll.UseVisualStyleBackColor = true;
            btnSaveAll.Click += btnSaveAll_Click;
            //
            // btnSaveAttachment
            //
            btnSaveAttachment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveAttachment.Location = new Point(692, 26);
            btnSaveAttachment.Name = "btnSaveAttachment";
            btnSaveAttachment.Size = new Size(116, 28);
            btnSaveAttachment.TabIndex = 2;
            btnSaveAttachment.Text = "Lưu tệp...";
            btnSaveAttachment.UseVisualStyleBackColor = true;
            btnSaveAttachment.Click += btnSaveAttachment_Click;
            //
            // lstAttachments
            //
            lstAttachments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstAttachments.FormattingEnabled = true;
            lstAttachments.HorizontalScrollbar = true;
            lstAttachments.IntegralHeight = false;
            lstAttachments.ItemHeight = 15;
            lstAttachments.Location = new Point(12, 26);
            lstAttachments.Name = "lstAttachments";
            lstAttachments.Size = new Size(670, 66);
            lstAttachments.TabIndex = 1;
            lstAttachments.DoubleClick += lstAttachments_DoubleClick;
            //
            // lblAttachments
            //
            lblAttachments.AutoSize = true;
            lblAttachments.Location = new Point(12, 6);
            lblAttachments.Name = "lblAttachments";
            lblAttachments.Size = new Size(76, 15);
            lblAttachments.TabIndex = 0;
            lblAttachments.Text = "Tệp đính kèm";
            //
            // pnlActions
            //
            pnlActions.Controls.Add(btnForward);
            pnlActions.Controls.Add(btnReplyAll);
            pnlActions.Controls.Add(btnReply);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 132);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(820, 40);
            pnlActions.TabIndex = 1;
            //
            // btnForward
            //
            btnForward.Location = new Point(264, 6);
            btnForward.Name = "btnForward";
            btnForward.Size = new Size(110, 28);
            btnForward.TabIndex = 2;
            btnForward.Text = "Chuyển tiếp";
            btnForward.UseVisualStyleBackColor = true;
            btnForward.Click += btnForward_Click;
            //
            // btnReplyAll
            //
            btnReplyAll.Location = new Point(128, 6);
            btnReplyAll.Name = "btnReplyAll";
            btnReplyAll.Size = new Size(130, 28);
            btnReplyAll.TabIndex = 1;
            btnReplyAll.Text = "Trả lời tất cả";
            btnReplyAll.UseVisualStyleBackColor = true;
            btnReplyAll.Click += btnReplyAll_Click;
            //
            // btnReply
            //
            btnReply.Location = new Point(12, 6);
            btnReply.Name = "btnReply";
            btnReply.Size = new Size(110, 28);
            btnReply.TabIndex = 0;
            btnReply.Text = "Trả lời";
            btnReply.UseVisualStyleBackColor = true;
            btnReply.Click += btnReply_Click;
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblSubject);
            pnlHeader.Controls.Add(lblCc);
            pnlHeader.Controls.Add(lblCcCaption);
            pnlHeader.Controls.Add(lblDate);
            pnlHeader.Controls.Add(lblDateCaption);
            pnlHeader.Controls.Add(lblTo);
            pnlHeader.Controls.Add(lblToCaption);
            pnlHeader.Controls.Add(lblFrom);
            pnlHeader.Controls.Add(lblFromCaption);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(820, 132);
            pnlHeader.TabIndex = 0;
            //
            // lblSubject
            //
            lblSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubject.AutoEllipsis = true;
            lblSubject.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSubject.Location = new Point(12, 98);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(796, 28);
            lblSubject.TabIndex = 8;
            lblSubject.Text = "Tiêu đề";
            lblSubject.UseMnemonic = false;
            //
            // lblCc
            //
            lblCc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCc.AutoEllipsis = true;
            lblCc.Location = new Point(80, 76);
            lblCc.Name = "lblCc";
            lblCc.Size = new Size(728, 18);
            lblCc.TabIndex = 7;
            lblCc.UseMnemonic = false;
            //
            // lblCcCaption
            //
            lblCcCaption.AutoSize = true;
            lblCcCaption.ForeColor = SystemColors.GrayText;
            lblCcCaption.Location = new Point(12, 76);
            lblCcCaption.Name = "lblCcCaption";
            lblCcCaption.Size = new Size(23, 15);
            lblCcCaption.TabIndex = 6;
            lblCcCaption.Text = "Cc:";
            //
            // lblDate
            //
            lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDate.AutoEllipsis = true;
            lblDate.Location = new Point(80, 54);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(728, 18);
            lblDate.TabIndex = 5;
            //
            // lblDateCaption
            //
            lblDateCaption.AutoSize = true;
            lblDateCaption.ForeColor = SystemColors.GrayText;
            lblDateCaption.Location = new Point(12, 54);
            lblDateCaption.Name = "lblDateCaption";
            lblDateCaption.Size = new Size(39, 15);
            lblDateCaption.TabIndex = 4;
            lblDateCaption.Text = "Ngày:";
            //
            // lblTo
            //
            lblTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTo.AutoEllipsis = true;
            lblTo.Location = new Point(80, 32);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(728, 18);
            lblTo.TabIndex = 3;
            lblTo.UseMnemonic = false;
            //
            // lblToCaption
            //
            lblToCaption.AutoSize = true;
            lblToCaption.ForeColor = SystemColors.GrayText;
            lblToCaption.Location = new Point(12, 32);
            lblToCaption.Name = "lblToCaption";
            lblToCaption.Size = new Size(30, 15);
            lblToCaption.TabIndex = 2;
            lblToCaption.Text = "Đến:";
            //
            // lblFrom
            //
            lblFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFrom.AutoEllipsis = true;
            lblFrom.Location = new Point(80, 10);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(728, 18);
            lblFrom.TabIndex = 1;
            lblFrom.UseMnemonic = false;
            //
            // lblFromCaption
            //
            lblFromCaption.AutoSize = true;
            lblFromCaption.ForeColor = SystemColors.GrayText;
            lblFromCaption.Location = new Point(12, 10);
            lblFromCaption.Name = "lblFromCaption";
            lblFromCaption.Size = new Size(23, 15);
            lblFromCaption.TabIndex = 0;
            lblFromCaption.Text = "Từ:";
            //
            // ReadMailForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 660);
            // Thứ tự Add quyết định thứ tự dock: control thêm sau được dock trước (nằm ngoài cùng).
            Controls.Add(webBody);
            Controls.Add(txtFallback);
            Controls.Add(pnlAttachments);
            Controls.Add(pnlActions);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(560, 420);
            Name = "ReadMailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đọc thư";
            FormClosed += ReadMailForm_FormClosed;
            Load += ReadMailForm_Load;
            ((System.ComponentModel.ISupportInitialize)webBody).EndInit();
            pnlAttachments.ResumeLayout(false);
            pnlAttachments.PerformLayout();
            pnlActions.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblFromCaption;
        private Label lblFrom;
        private Label lblToCaption;
        private Label lblTo;
        private Label lblDateCaption;
        private Label lblDate;
        private Label lblCcCaption;
        private Label lblCc;
        private Label lblSubject;
        private Panel pnlActions;
        private Button btnReply;
        private Button btnReplyAll;
        private Button btnForward;
        private Panel pnlAttachments;
        private Label lblAttachments;
        private ListBox lstAttachments;
        private Button btnSaveAttachment;
        private Button btnSaveAll;
        private Microsoft.Web.WebView2.WinForms.WebView2 webBody;
        private TextBox txtFallback;
    }
}
