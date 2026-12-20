namespace Bai1;

partial class Form1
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
        btnSend = new Button();
        lblFrom = new Label();
        txtFrom = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblTo = new Label();
        txtTo = new TextBox();
        lblToHint = new Label();
        lblSubject = new Label();
        txtSubject = new TextBox();
        lblBody = new Label();
        txtBody = new TextBox();
        SuspendLayout();
        //
        // btnSend
        //
        btnSend.Location = new Point(12, 12);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(85, 40);
        btnSend.TabIndex = 6;
        btnSend.Text = "SEND";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += btnSend_Click;
        //
        // lblFrom
        //
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(115, 15);
        lblFrom.Name = "lblFrom";
        lblFrom.Text = "From:";
        //
        // txtFrom
        //
        txtFrom.Location = new Point(215, 12);
        txtFrom.Name = "txtFrom";
        txtFrom.PlaceholderText = "tenban@gmail.com";
        txtFrom.Size = new Size(300, 23);
        txtFrom.TabIndex = 0;
        //
        // lblPassword
        //
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(115, 47);
        lblPassword.Name = "lblPassword";
        lblPassword.Text = "App Password:";
        //
        // txtPassword
        //
        txtPassword.Location = new Point(215, 44);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(300, 23);
        txtPassword.TabIndex = 1;
        txtPassword.UseSystemPasswordChar = true;
        //
        // lblTo
        //
        lblTo.AutoSize = true;
        lblTo.Location = new Point(115, 79);
        lblTo.Name = "lblTo";
        lblTo.Text = "To:";
        //
        // txtTo
        //
        txtTo.Location = new Point(215, 76);
        txtTo.Name = "txtTo";
        txtTo.Size = new Size(300, 23);
        txtTo.TabIndex = 2;
        //
        // lblToHint
        //
        lblToHint.AutoSize = true;
        lblToHint.ForeColor = SystemColors.GrayText;
        lblToHint.Location = new Point(525, 79);
        lblToHint.Name = "lblToHint";
        lblToHint.Text = "Nhiều người nhận: cách nhau bằng dấu phẩy";
        //
        // lblSubject
        //
        lblSubject.AutoSize = true;
        lblSubject.Location = new Point(12, 121);
        lblSubject.Name = "lblSubject";
        lblSubject.Text = "Subject:";
        //
        // txtSubject
        //
        txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSubject.Location = new Point(115, 118);
        txtSubject.Name = "txtSubject";
        txtSubject.Size = new Size(633, 23);
        txtSubject.TabIndex = 3;
        //
        // lblBody
        //
        lblBody.AutoSize = true;
        lblBody.Location = new Point(12, 153);
        lblBody.Name = "lblBody";
        lblBody.Text = "Body:";
        //
        // txtBody
        //
        txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtBody.Location = new Point(115, 150);
        txtBody.Multiline = true;
        txtBody.Name = "txtBody";
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.Size = new Size(633, 360);
        txtBody.TabIndex = 4;
        //
        // Form1
        //
        AcceptButton = btnSend;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 522);
        Controls.Add(btnSend);
        Controls.Add(lblFrom);
        Controls.Add(txtFrom);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblTo);
        Controls.Add(txtTo);
        Controls.Add(lblToHint);
        Controls.Add(lblSubject);
        Controls.Add(txtSubject);
        Controls.Add(lblBody);
        Controls.Add(txtBody);
        MinimumSize = new Size(700, 450);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 1 - Gửi mail (SMTP)";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnSend;
    private Label lblFrom;
    private TextBox txtFrom;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblTo;
    private TextBox txtTo;
    private Label lblToHint;
    private Label lblSubject;
    private TextBox txtSubject;
    private Label lblBody;
    private TextBox txtBody;
}
