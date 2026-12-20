using System;
using System.Drawing;
using System.Windows.Forms;
using Bai5.Services;

namespace Bai5.Forms
{
    public partial class LoginForm : Form
    {
        private readonly FoodApiClient _apiClient;

        public LoginForm(FoodApiClient apiClient)
        {
            _apiClient = apiClient;
            InitializeComponent();
            txtUrl.Text = _apiClient.BaseUrl;
            txtUsername.Text = "baonv";
            txtPassword.Text = "123456";
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show(this, "Vui lòng nhập URL của API Server!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUrl.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(this, "Vui lòng nhập Username và Password!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _apiClient.BaseUrl = url;
            btnLogin.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                await _apiClient.LoginAsync(username, password);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Đăng nhập thất bại: " + ex.Message, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var signUp = new SignUpForm(_apiClient))
            {
                if (signUp.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = "";
                    txtPassword.Text = "";
                    txtUsername.Focus();
                }
            }
        }
    }
}
