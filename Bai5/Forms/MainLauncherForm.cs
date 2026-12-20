using System;
using System.Drawing;
using System.Windows.Forms;
using Bai5.Backend;
using Bai5.Services;

namespace Bai5.Forms
{
    public partial class MainLauncherForm : Form
    {
        private RestApiServer _sharedServer;

        public MainLauncherForm()
        {
            InitializeComponent();
        }

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            if (_sharedServer == null)
            {
                _sharedServer = new RestApiServer(5000);
            }

            var serverForm = new ServerForm(_sharedServer);
            serverForm.Show(this);
        }

        private void btnOpenClient_Click(object sender, EventArgs e)
        {
            string url = txtApiUrl.Text.Trim();
            if (string.IsNullOrWhiteSpace(url))
                url = "http://localhost:5000";

            // If auto start local server is enabled and URL points to localhost
            if (chkAutoServer.Checked && (url.Contains("localhost") || url.Contains("127.0.0.1")))
            {
                EnsureLocalServerRunning();
            }

            var client = new FoodApiClient(url);

            this.Hide();
            try
            {
                while (true)
                {
                    using (var loginForm = new LoginForm(client))
                    {
                        var loginResult = loginForm.ShowDialog();
                        if (loginResult != DialogResult.OK)
                            break; // User cancelled login

                        using (var mainClient = new ClientMainForm(client))
                        {
                            var clientResult = mainClient.ShowDialog();
                            if (clientResult == DialogResult.Retry)
                            {
                                // User clicked Logout -> back to login loop
                                continue;
                            }
                            break; // User closed app
                        }
                    }
                }
            }
            finally
            {
                if (!IsDisposed)
                    this.Show();
            }
        }

        private void EnsureLocalServerRunning()
        {
            try
            {
                if (_sharedServer == null)
                {
                    _sharedServer = new RestApiServer(5000);
                }

                if (!_sharedServer.IsRunning)
                {
                    _sharedServer.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không thể tự khởi động Local Server: " + ex.Message + "\nBạn có thể thử mở Server bằng nút 'Quản Lý REST API Server'.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MainLauncherForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_sharedServer != null)
            {
                _sharedServer.Dispose();
                _sharedServer = null;
            }
        }
    }
}
