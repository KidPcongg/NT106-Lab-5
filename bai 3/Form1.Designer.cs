namespace Bai3;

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
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblProtocol = new Label();
        rdoPOP = new RadioButton();
        rdoIMAP = new RadioButton();
        btnLogin = new Button();
        lblTotalTitle = new Label();
        lblTotal = new Label();
        lblRecentTitle = new Label();
        lblRecent = new Label();
        lvEmails = new ListView();
        colEmail = new ColumnHeader();
        colFrom = new ColumnHeader();
        colTime = new ColumnHeader();
        SuspendLayout();
        //
        // lblEmail
        //
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(24, 24);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(42, 17);
        lblEmail.TabIndex = 0;
        lblEmail.Text = "Email:";
        //
        // txtEmail
        //
        txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtEmail.Location = new Point(120, 21);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(476, 25);
        txtEmail.TabIndex = 1;
        //
        // lblPassword
        //
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(24, 58);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(67, 17);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Password:";
        //
        // txtPassword
        //
        txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.Location = new Point(120, 55);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(476, 25);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        //
        // lblProtocol
        //
        lblProtocol.AutoSize = true;
        lblProtocol.Location = new Point(24, 93);
        lblProtocol.Name = "lblProtocol";
        lblProtocol.Size = new Size(88, 17);
        lblProtocol.TabIndex = 4;
        lblProtocol.Text = "Phương thức:";
        //
        // rdoPOP
        //
        rdoPOP.AutoSize = true;
        rdoPOP.Checked = true;
        rdoPOP.Location = new Point(120, 91);
        rdoPOP.Name = "rdoPOP";
        rdoPOP.Size = new Size(52, 21);
        rdoPOP.TabIndex = 5;
        rdoPOP.TabStop = true;
        rdoPOP.Text = "POP";
        rdoPOP.UseVisualStyleBackColor = true;
        //
        // rdoIMAP
        //
        rdoIMAP.AutoSize = true;
        rdoIMAP.Location = new Point(200, 91);
        rdoIMAP.Name = "rdoIMAP";
        rdoIMAP.Size = new Size(58, 21);
        rdoIMAP.TabIndex = 6;
        rdoIMAP.Text = "IMAP";
        rdoIMAP.UseVisualStyleBackColor = true;
        //
        // btnLogin
        //
        btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogin.Location = new Point(640, 21);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(156, 59);
        btnLogin.TabIndex = 7;
        btnLogin.Text = "LOGIN";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        //
        // lblTotalTitle
        //
        lblTotalTitle.AutoSize = true;
        lblTotalTitle.Location = new Point(24, 130);
        lblTotalTitle.Name = "lblTotalTitle";
        lblTotalTitle.Size = new Size(38, 17);
        lblTotalTitle.TabIndex = 8;
        lblTotalTitle.Text = "Total:";
        //
        // lblTotal
        //
        lblTotal.AutoSize = true;
        lblTotal.Location = new Point(72, 130);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(15, 17);
        lblTotal.TabIndex = 9;
        lblTotal.Text = "0";
        //
        // lblRecentTitle
        //
        lblRecentTitle.AutoSize = true;
        lblRecentTitle.Location = new Point(160, 130);
        lblRecentTitle.Name = "lblRecentTitle";
        lblRecentTitle.Size = new Size(50, 17);
        lblRecentTitle.TabIndex = 10;
        lblRecentTitle.Text = "Recent:";
        //
        // lblRecent
        //
        lblRecent.AutoSize = true;
        lblRecent.Location = new Point(220, 130);
        lblRecent.Name = "lblRecent";
        lblRecent.Size = new Size(15, 17);
        lblRecent.TabIndex = 11;
        lblRecent.Text = "0";
        //
        // lvEmails
        //
        lvEmails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lvEmails.Columns.AddRange(new ColumnHeader[] { colEmail, colFrom, colTime });
        lvEmails.FullRowSelect = true;
        lvEmails.GridLines = true;
        lvEmails.Location = new Point(24, 160);
        lvEmails.Name = "lvEmails";
        lvEmails.Size = new Size(772, 296);
        lvEmails.TabIndex = 12;
        lvEmails.UseCompatibleStateImageBehavior = false;
        lvEmails.View = View.Details;
        //
        // colEmail
        //
        colEmail.Text = "Email";
        colEmail.Width = 345;
        //
        // colFrom
        //
        colFrom.Text = "From";
        colFrom.Width = 245;
        //
        // colTime
        //
        colTime.Text = "Thời gian";
        colTime.Width = 178;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 480);
        Controls.Add(lvEmails);
        Controls.Add(lblRecent);
        Controls.Add(lblRecentTitle);
        Controls.Add(lblTotal);
        Controls.Add(lblTotalTitle);
        Controls.Add(btnLogin);
        Controls.Add(rdoIMAP);
        Controls.Add(rdoPOP);
        Controls.Add(lblProtocol);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtEmail);
        Controls.Add(lblEmail);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(640, 380);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 3 - Đọc Mail (POP / IMAP)";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblProtocol = null!;
    private RadioButton rdoPOP = null!;
    private RadioButton rdoIMAP = null!;
    private Button btnLogin = null!;
    private Label lblTotalTitle = null!;
    private Label lblTotal = null!;
    private Label lblRecentTitle = null!;
    private Label lblRecent = null!;
    private ListView lvEmails = null!;
    private ColumnHeader colEmail = null!;
    private ColumnHeader colFrom = null!;
    private ColumnHeader colTime = null!;
}
