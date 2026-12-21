#nullable disable
namespace EmailClient.Forms
{
    partial class ComposeForm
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
            lblFrom = new Label();
            txtFrom = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblTo = new Label();
            txtTo = new TextBox();
            lblCc = new Label();
            txtCc = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblBody = new Label();
            chkHtml = new CheckBox();
            txtBody = new TextBox();
            lblAttachments = new Label();
            lstAttachments = new ListBox();
            btnAddAttachment = new Button();
            btnRemoveAttachment = new Button();
            lblAttachmentInfo = new Label();
            btnSend = new Button();
            SuspendLayout();
            //
            // lblFrom
            //
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(14, 17);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(35, 15);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From";
            //
            // txtFrom
            //
            txtFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFrom.Location = new Point(100, 14);
            txtFrom.Name = "txtFrom";
            txtFrom.ReadOnly = true;
            txtFrom.Size = new Size(546, 23);
            txtFrom.TabIndex = 1;
            txtFrom.TabStop = false;
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(14, 46);
            lblName.Name = "lblName";
            lblName.Size = new Size(74, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Tên hiển thị";
            //
            // txtName
            //
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(100, 43);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Tên người nhận sẽ thấy, vd. Nguyễn Văn A";
            txtName.Size = new Size(546, 23);
            txtName.TabIndex = 3;
            //
            // lblTo
            //
            lblTo.AutoSize = true;
            lblTo.Location = new Point(14, 75);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(55, 15);
            lblTo.TabIndex = 4;
            lblTo.Text = "Đến (To)";
            //
            // txtTo
            //
            txtTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTo.Location = new Point(100, 72);
            txtTo.Name = "txtTo";
            txtTo.PlaceholderText = "a@gmail.com, b@gmail.com";
            txtTo.Size = new Size(546, 23);
            txtTo.TabIndex = 5;
            //
            // lblCc
            //
            lblCc.AutoSize = true;
            lblCc.Location = new Point(14, 104);
            lblCc.Name = "lblCc";
            lblCc.Size = new Size(21, 15);
            lblCc.TabIndex = 6;
            lblCc.Text = "Cc";
            //
            // txtCc
            //
            txtCc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCc.Location = new Point(100, 101);
            txtCc.Name = "txtCc";
            txtCc.PlaceholderText = "(không bắt buộc)";
            txtCc.Size = new Size(546, 23);
            txtCc.TabIndex = 7;
            //
            // lblSubject
            //
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(14, 133);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(45, 15);
            lblSubject.TabIndex = 8;
            lblSubject.Text = "Tiêu đề";
            //
            // txtSubject
            //
            txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.Location = new Point(100, 130);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(546, 23);
            txtSubject.TabIndex = 9;
            //
            // lblBody
            //
            lblBody.AutoSize = true;
            lblBody.Location = new Point(14, 162);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(54, 15);
            lblBody.TabIndex = 10;
            lblBody.Text = "Nội dung";
            //
            // chkHtml
            //
            chkHtml.AutoSize = true;
            chkHtml.Location = new Point(100, 161);
            chkHtml.Name = "chkHtml";
            chkHtml.Size = new Size(134, 19);
            chkHtml.TabIndex = 11;
            chkHtml.Text = "Gửi dưới dạng HTML";
            chkHtml.UseVisualStyleBackColor = true;
            //
            // txtBody
            //
            txtBody.AcceptsReturn = true;
            txtBody.AcceptsTab = true;
            txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtBody.Location = new Point(100, 186);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(546, 250);
            txtBody.TabIndex = 12;
            //
            // lblAttachments
            //
            lblAttachments.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAttachments.AutoSize = true;
            lblAttachments.Location = new Point(14, 447);
            lblAttachments.Name = "lblAttachments";
            lblAttachments.Size = new Size(55, 15);
            lblAttachments.TabIndex = 13;
            lblAttachments.Text = "Đính kèm";
            //
            // lstAttachments
            //
            lstAttachments.AllowDrop = true;
            lstAttachments.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstAttachments.FormattingEnabled = true;
            lstAttachments.HorizontalScrollbar = true;
            lstAttachments.IntegralHeight = false;
            lstAttachments.ItemHeight = 15;
            lstAttachments.Location = new Point(100, 444);
            lstAttachments.Name = "lstAttachments";
            lstAttachments.SelectionMode = SelectionMode.MultiExtended;
            lstAttachments.Size = new Size(424, 94);
            lstAttachments.TabIndex = 14;
            lstAttachments.DragDrop += lstAttachments_DragDrop;
            lstAttachments.DragEnter += lstAttachments_DragEnter;
            lstAttachments.KeyDown += lstAttachments_KeyDown;
            //
            // btnAddAttachment
            //
            btnAddAttachment.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAddAttachment.Location = new Point(534, 444);
            btnAddAttachment.Name = "btnAddAttachment";
            btnAddAttachment.Size = new Size(112, 28);
            btnAddAttachment.TabIndex = 15;
            btnAddAttachment.Text = "Thêm tệp...";
            btnAddAttachment.UseVisualStyleBackColor = true;
            btnAddAttachment.Click += btnAddAttachment_Click;
            //
            // btnRemoveAttachment
            //
            btnRemoveAttachment.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRemoveAttachment.Location = new Point(534, 478);
            btnRemoveAttachment.Name = "btnRemoveAttachment";
            btnRemoveAttachment.Size = new Size(112, 28);
            btnRemoveAttachment.TabIndex = 16;
            btnRemoveAttachment.Text = "Gỡ tệp";
            btnRemoveAttachment.UseVisualStyleBackColor = true;
            btnRemoveAttachment.Click += btnRemoveAttachment_Click;
            //
            // lblAttachmentInfo
            //
            lblAttachmentInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAttachmentInfo.AutoSize = true;
            lblAttachmentInfo.ForeColor = SystemColors.GrayText;
            lblAttachmentInfo.Location = new Point(100, 546);
            lblAttachmentInfo.Name = "lblAttachmentInfo";
            lblAttachmentInfo.Size = new Size(120, 15);
            lblAttachmentInfo.TabIndex = 17;
            lblAttachmentInfo.Text = "Chưa có tệp đính kèm";
            //
            // btnSend
            //
            btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSend.Location = new Point(534, 572);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(112, 30);
            btnSend.TabIndex = 18;
            btnSend.Text = "Gửi";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            //
            // ComposeForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 614);
            Controls.Add(btnSend);
            Controls.Add(lblAttachmentInfo);
            Controls.Add(btnRemoveAttachment);
            Controls.Add(btnAddAttachment);
            Controls.Add(lstAttachments);
            Controls.Add(lblAttachments);
            Controls.Add(txtBody);
            Controls.Add(chkHtml);
            Controls.Add(lblBody);
            Controls.Add(txtSubject);
            Controls.Add(lblSubject);
            Controls.Add(txtCc);
            Controls.Add(lblCc);
            Controls.Add(txtTo);
            Controls.Add(lblTo);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtFrom);
            Controls.Add(lblFrom);
            KeyPreview = true;
            MinimumSize = new Size(520, 520);
            Name = "ComposeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Soạn thư mới";
            Shown += ComposeForm_Shown;
            KeyDown += ComposeForm_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblName;
        private TextBox txtName;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblCc;
        private TextBox txtCc;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblBody;
        private CheckBox chkHtml;
        private TextBox txtBody;
        private Label lblAttachments;
        private ListBox lstAttachments;
        private Button btnAddAttachment;
        private Button btnRemoveAttachment;
        private Label lblAttachmentInfo;
        private Button btnSend;
    }
}
