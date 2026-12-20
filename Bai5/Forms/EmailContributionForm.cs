using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Bai5.Models;
using Bai5.Services;

namespace Bai5.Forms
{
    public partial class EmailContributionForm : Form
    {
        private readonly FoodApiClient _apiClient;
        private readonly string _configPath;
        private readonly Dictionary<string, string> _attachmentPaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public bool HasNewDishes { get; private set; }

        public EmailContributionForm(FoodApiClient apiClient)
        {
            _apiClient = apiClient;
            _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "email_config.json");
            InitializeComponent();
            cboSmtpPort.SelectedIndex = 0; // 587 (STARTTLS)
        }

        private void EmailContributionForm_Load(object sender, EventArgs e)
        {
            LoadSavedConfig();
            ApplyEnvironmentDefaults();
        }

        private void ApplyEnvironmentDefaults()
        {
            string envUser = Environment.GetEnvironmentVariable("GMAIL_USER");
            if (!string.IsNullOrWhiteSpace(envUser))
            {
                if (string.IsNullOrWhiteSpace(txtSmtpEmail.Text))
                    txtSmtpEmail.Text = envUser;
                if (string.IsNullOrWhiteSpace(txtImapEmail.Text))
                    txtImapEmail.Text = envUser;
            }

            string envPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");
            if (!string.IsNullOrWhiteSpace(envPassword))
            {
                if (string.IsNullOrWhiteSpace(txtSmtpPassword.Text))
                    txtSmtpPassword.Text = envPassword;
                if (string.IsNullOrWhiteSpace(txtImapPassword.Text))
                    txtImapPassword.Text = envPassword;
            }
        }

        private void LoadSavedConfig()
        {
            try
            {
                if (!File.Exists(_configPath))
                    return;

                string json = File.ReadAllText(_configPath, Encoding.UTF8);
                var cfg = JsonSerializer.Deserialize<EmailClientConfig>(json);
                if (cfg == null)
                    return;

                txtImapEmail.Text = cfg.ImapEmail ?? string.Empty;
                txtImapPassword.Text = cfg.ImapPassword ?? string.Empty;
                txtSubjectFilter.Text = "Đóng góp món ăn";
                txtSendSubject.Text = "Đóng góp món ăn";
                chkMarkAsRead.Checked = cfg.MarkAsRead;

                txtSmtpHost.Text = string.IsNullOrWhiteSpace(cfg.SmtpHost) ? "smtp.gmail.com" : cfg.SmtpHost;
                cboSmtpPort.SelectedIndex = cfg.SmtpSecurityIndex == 1 ? 1 : 0;
                txtSenderName.Text = cfg.SmtpSenderName ?? string.Empty;
                txtSmtpEmail.Text = cfg.SmtpSenderEmail ?? string.Empty;
                txtSmtpPassword.Text = cfg.SmtpPassword ?? string.Empty;
                txtRecipientEmail.Text = cfg.SmtpRecipientEmail ?? string.Empty;

                chkRememberConfig.Checked = cfg.RememberConfig;
            }
            catch { }
        }

        private void SaveOrClearConfig()
        {
            try
            {
                if (!chkRememberConfig.Checked)
                {
                    if (File.Exists(_configPath))
                        File.Delete(_configPath);
                    return;
                }

                string dir = Path.GetDirectoryName(_configPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var cfg = new EmailClientConfig
                {
                    ImapHost = "imap.gmail.com",
                    ImapPort = 993,
                    ImapUseSsl = true,
                    ImapEmail = txtImapEmail.Text.Trim(),
                    ImapPassword = txtImapPassword.Text,
                    SubjectFilter = "Đóng góp món ăn",
                    MarkAsRead = chkMarkAsRead.Checked,
                    SmtpHost = txtSmtpHost.Text.Trim(),
                    SmtpPort = cboSmtpPort.SelectedIndex == 1 ? 465 : 587,
                    SmtpSecurityIndex = cboSmtpPort.SelectedIndex == 1 ? 1 : 0,
                    SmtpSenderName = txtSenderName.Text.Trim(),
                    SmtpSenderEmail = txtSmtpEmail.Text.Trim(),
                    SmtpPassword = txtSmtpPassword.Text,
                    SmtpRecipientEmail = txtRecipientEmail.Text.Trim(),
                    RememberConfig = true
                };

                string json = JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_configPath, json, Encoding.UTF8);
            }
            catch { }
        }

        private void chkShowImapPass_CheckedChanged(object sender, EventArgs e)
        {
            txtImapPassword.UseSystemPasswordChar = !chkShowImapPass.Checked;
        }

        private void chkShowSmtpPass_CheckedChanged(object sender, EventArgs e)
        {
            txtSmtpPassword.UseSystemPasswordChar = !chkShowSmtpPass.Checked;
        }

        private void btnAddAttachment_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Chọn tệp ảnh đính kèm",
                Multiselect = true,
                Filter = "Hình ảnh (*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp|Tất cả tệp (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            bool singleFile = dialog.FileNames.Length == 1;
            foreach (string path in dialog.FileNames)
            {
                string fileName = Path.GetFileName(path);
                _attachmentPaths[fileName] = path;

                if (singleFile && !string.IsNullOrWhiteSpace(txtSendBody.Text))
                {
                    string current = txtSendBody.Text.TrimEnd('\r', '\n');
                    int lastBreak = current.LastIndexOf('\n');
                    string lastLine = lastBreak >= 0 ? current.Substring(lastBreak + 1) : current;
                    if (!string.IsNullOrWhiteSpace(lastLine) && !lastLine.Contains(';'))
                    {
                        txtSendBody.Text = $"{current};{fileName}";
                        continue;
                    }
                }

                string dishName = Path.GetFileNameWithoutExtension(fileName);
                string entry = $"{dishName};{fileName}";
                txtSendBody.Text = string.IsNullOrWhiteSpace(txtSendBody.Text)
                    ? entry
                    : txtSendBody.Text.TrimEnd() + "\r\n" + entry;
            }
        }

        private async void btnSyncEmail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImapEmail.Text) || string.IsNullOrWhiteSpace(txtImapPassword.Text))
            {
                MessageBox.Show(this, "Vui lòng nhập Email và App Password để kết nối IMAP.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveOrClearConfig();
            btnSyncEmail.Enabled = false;
            Cursor = Cursors.WaitCursor;
            txtSyncLog.Text = "Đang kết nối IMAP và quét email chưa đọc...\r\n";

            try
            {
                var req = new EmailSyncRequest
                {
                    ImapHost = "imap.gmail.com",
                    ImapPort = 993,
                    UseSsl = true,
                    Email = txtImapEmail.Text.Trim(),
                    Password = txtImapPassword.Text,
                    SubjectFilter = "Đóng góp món ăn",
                    MarkAsRead = chkMarkAsRead.Checked
                };

                var resp = await _apiClient.SyncEmailContributionsAsync(req);
                if (resp.AddedCount > 0)
                {
                    HasNewDishes = true;
                }

                var sb = new StringBuilder();
                sb.AppendLine(resp.Message);
                sb.AppendLine($"- Email chưa đọc đã quét: {resp.EmailsScanned}");
                sb.AppendLine($"- Email khớp tiêu đề: {resp.EmailsMatched}");
                sb.AppendLine($"- Email đã đánh dấu đã đọc: {resp.EmailsMarkedRead}");
                sb.AppendLine($"- Món ăn thêm mới: {resp.AddedCount}");
                sb.AppendLine($"- Món ăn trùng bỏ qua: {resp.SkippedDuplicateCount}");
                if (resp.InvalidLineCount > 0)
                    sb.AppendLine($"- Dòng sai định dạng: {resp.InvalidLineCount}");

                if (resp.Details != null && resp.Details.Count > 0)
                {
                    sb.AppendLine();
                    sb.AppendLine("Chi tiết:");
                    foreach (var line in resp.Details)
                        sb.AppendLine("  * " + line);
                }

                if (resp.AddedDishes != null && resp.AddedDishes.Count > 0)
                {
                    sb.AppendLine();
                    sb.AppendLine("Danh sách món mới:");
                    foreach (var d in resp.AddedDishes)
                        sb.AppendLine($"  + {d.TenMonAn} (Đóng góp: {d.NguoiDongGop})");
                }

                txtSyncLog.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                txtSyncLog.Text = "Lỗi đồng bộ Email:\r\n" + ex.Message;
                MessageBox.Show(this, ex.Message, "Lỗi đồng bộ Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSyncEmail.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private async void btnSendEmail_Click(object sender, EventArgs e)
        {
            if (!ValidateSmtpInputs(out string validationError))
            {
                MessageBox.Show(this, validationError, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveOrClearConfig();
            btnSendEmail.Enabled = false;
            Cursor = Cursors.WaitCursor;
            lblSendStatus.ForeColor = Color.FromArgb(13, 110, 253);
            lblSendStatus.Text = "Trạng thái: Đang kết nối và gửi email...";
            txtProtocolLog.Clear();

            try
            {
                var (port, securityMode) = cboSmtpPort.SelectedIndex == 1
                    ? (465, "SslOnConnect")
                    : (587, "StartTls");

                var attachments = new List<EmailAttachmentDto>();
                string bodyText = txtSendBody.Text ?? string.Empty;
                foreach (var kv in _attachmentPaths)
                {
                    if (!bodyText.Contains(kv.Key, StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (File.Exists(kv.Value))
                    {
                        byte[] bytes = await File.ReadAllBytesAsync(kv.Value);
                        attachments.Add(new EmailAttachmentDto
                        {
                            FileName = kv.Key,
                            ContentBase64 = Convert.ToBase64String(bytes)
                        });
                    }
                }

                var req = new EmailSendContributionRequest
                {
                    SmtpHost = txtSmtpHost.Text.Trim(),
                    SmtpPort = port,
                    SecurityMode = securityMode,
                    SenderName = txtSenderName.Text.Trim(),
                    SenderEmail = txtSmtpEmail.Text.Trim(),
                    Password = txtSmtpPassword.Text,
                    Recipients = txtRecipientEmail.Text.Trim(),
                    Subject = "Đóng góp món ăn",
                    Body = txtSendBody.Text,
                    Attachments = attachments
                };

                var result = await _apiClient.SendEmailContributionAsync(req);
                txtProtocolLog.Text = result.ProtocolLog ?? string.Empty;

                if (result.Success)
                {
                    lblSendStatus.ForeColor = Color.FromArgb(25, 135, 84);
                    lblSendStatus.Text = "Trạng thái: Gửi email thành công!";
                    MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblSendStatus.ForeColor = Color.FromArgb(220, 53, 69);
                    lblSendStatus.Text = "Trạng thái: Gửi thất bại (xem log giao thức bên dưới).";
                    MessageBox.Show(this, result.Message, "Gửi thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                lblSendStatus.ForeColor = Color.FromArgb(220, 53, 69);
                lblSendStatus.Text = "Trạng thái: Gửi thất bại.";
                MessageBox.Show(this, ex.Message, "Lỗi gửi Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSendEmail.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private bool ValidateSmtpInputs(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(txtSmtpHost.Text))
            {
                errorMessage = "Vui lòng nhập SMTP Host (vd: smtp.gmail.com).";
                txtSmtpHost.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSmtpEmail.Text))
            {
                errorMessage = "Vui lòng nhập địa chỉ Email gửi.";
                txtSmtpEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSmtpPassword.Text))
            {
                errorMessage = "Vui lòng nhập App Password của Gmail.";
                txtSmtpPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRecipientEmail.Text))
            {
                errorMessage = "Vui lòng nhập ít nhất một địa chỉ người nhận.";
                txtRecipientEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSendSubject.Text))
            {
                errorMessage = "Vui lòng nhập tiêu đề email.";
                txtSendSubject.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSendBody.Text))
            {
                errorMessage = "Vui lòng nhập mô tả món ăn.";
                txtSendBody.Focus();
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
