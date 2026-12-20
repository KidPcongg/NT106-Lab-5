using System;
using System.Drawing;
using System.Windows.Forms;
using Bai5.Models;
using Bai5.Services;

namespace Bai5.Forms
{
    public partial class SignUpForm : Form
    {
        private readonly FoodApiClient _apiClient;

        public SignUpForm(FoodApiClient apiClient)
        {
            _apiClient = apiClient;
            InitializeComponent();
            cboLanguage.SelectedIndex = 0; // vi
            rdoMale.Checked = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtEmail.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            dtpBirthday.Value = new DateTime(2003, 1, 1);
            cboLanguage.SelectedIndex = 0;
            rdoMale.Checked = true;
            txtUsername.Focus();
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(this, "Username và Password là bắt buộc!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            btnSubmit.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                var req = new SignUpRequest
                {
                    Username = username,
                    Password = password,
                    Email = txtEmail.Text.Trim(),
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Birthday = dtpBirthday.Value.ToString("yyyy-MM-dd"),
                    Language = cboLanguage.SelectedItem?.ToString() ?? "vi",
                    Sex = rdoMale.Checked ? "Male" : "Female"
                };

                await _apiClient.SignUpAsync(req);
                MessageBox.Show(this, "Đăng ký tài khoản thành công! Bạn có thể đăng nhập ngay bây giờ.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Đăng ký thất bại: " + ex.Message, "Lỗi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSubmit.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
