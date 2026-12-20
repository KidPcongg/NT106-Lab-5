using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Bai5.Backend;

namespace Bai5.Forms
{
    public partial class ServerForm : Form
    {
        private RestApiServer _server;

        public ServerForm(RestApiServer server = null)
        {
            _server = server;
            InitializeComponent();

            if (_server != null)
            {
                txtPort.Text = _server.Port.ToString();
                _server.RequestLogged += OnServerRequestLogged;
                UpdateUiState(_server.IsRunning);
            }
            else
            {
                UpdateUiState(false);
            }
        }

        private void UpdateUiState(bool running)
        {
            btnStartStop.Text = running ? "Dừng Server" : "Khởi Động Server";
            btnStartStop.BackColor = running ? Color.IndianRed : Color.ForestGreen;
            txtPort.Enabled = !running;

            if (running)
            {
                string port = _server?.Port.ToString() ?? txtPort.Text.Trim();
                if (_server != null && _server.IsLanEnabled)
                {
                    var lanIps = RestApiServer.GetLocalLanIPv4Addresses();
                    lblStatus.Text = lanIps.Count > 0
                        ? $"● LAN: http://{lanIps[0]}:{port}/"
                        : $"● Server đang chạy tại cổng {port} (LAN + Localhost)";
                    lblStatus.ForeColor = Color.DarkGreen;
                }
                else
                {
                    lblStatus.Text = $"● Chỉ Localhost: http://localhost:{port}/ (chưa mở LAN)";
                    lblStatus.ForeColor = Color.DarkOrange;
                }
            }
            else
            {
                lblStatus.Text = "○ Server đang tắt.";
                lblStatus.ForeColor = Color.Gray;
            }

            btnTestBrowser.Enabled = running;
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (_server != null && _server.IsRunning)
            {
                _server.Stop();
                UpdateUiState(false);
                AddLog("INFO", "Server", 200, "Đã dừng API Server.");
            }
            else
            {
                if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
                {
                    MessageBox.Show(this, "Cổng Port không hợp lệ (1 - 65535).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    if (_server == null || _server.Port != port)
                    {
                        if (_server != null)
                        {
                            _server.RequestLogged -= OnServerRequestLogged;
                            _server.Dispose();
                        }
                        _server = new RestApiServer(port);
                        _server.RequestLogged += OnServerRequestLogged;
                    }

                    _server.Start();
                    UpdateUiState(true);
                    AddLog("INFO", "Server", 200, $"API Server đã sẵn sàng lắng nghe tại cổng {port}.");

                    if (_server.IsLanEnabled)
                    {
                        var lanIps = RestApiServer.GetLocalLanIPv4Addresses();
                        if (lanIps.Count > 0)
                        {
                            foreach (var ip in lanIps)
                            {
                                AddLog("INFO", $"http://{ip}:{port}", 200, "LAN Ready");
                            }
                        }
                        else
                        {
                            AddLog("INFO", $"http://+:{port}", 200, "LAN Ready (không tìm thấy IP LAN)");
                        }
                    }
                    else
                    {
                        AddLog("WARN", $"http://localhost:{port}", 403, $"Chỉ chạy Localhost. Chạy Admin lệnh: netsh http add urlacl url=http://+:{port}/ user=Everyone");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Không thể khởi động Server: " + ex.Message, "Lỗi Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateUiState(false);
                }
            }
        }

        private void OnServerRequestLogged(string method, string path, int statusCode, string clientIp)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    AddLog(method, path, statusCode, clientIp);
                });
            }
            catch { }
        }

        private void AddLog(string method, string path, int statusCode, string clientIp)
        {
            var item = new ListViewItem(DateTime.Now.ToString("HH:mm:ss"));
            item.SubItems.Add(method);
            item.SubItems.Add(path);
            item.SubItems.Add(statusCode.ToString());
            item.SubItems.Add(clientIp);

            if (statusCode >= 200 && statusCode < 300)
                item.ForeColor = Color.DarkGreen;
            else if (statusCode >= 400 && statusCode < 500)
                item.ForeColor = Color.DarkOrange;
            else if (statusCode >= 500)
                item.ForeColor = Color.Red;

            lvLogs.Items.Insert(0, item);
            if (lvLogs.Items.Count > 300)
                lvLogs.Items.RemoveAt(lvLogs.Items.Count - 1);
        }

        private void btnClearLogs_Click(object sender, EventArgs e)
        {
            lvLogs.Items.Clear();
        }

        private void btnTestBrowser_Click(object sender, EventArgs e)
        {
            try
            {
                string url = $"http://localhost:{txtPort.Text.Trim()}/docs";
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không thể mở trình duyệt: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Do not stop server if parent keeps it running, just detach log
            if (_server != null)
            {
                _server.RequestLogged -= OnServerRequestLogged;
            }
        }
    }
}
