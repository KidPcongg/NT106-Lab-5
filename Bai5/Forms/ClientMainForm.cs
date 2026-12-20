using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bai5.Models;
using Bai5.Services;

namespace Bai5.Forms
{
    public partial class ClientMainForm : Form
    {
        private readonly FoodApiClient _apiClient;
        private bool _myDishesOnly = false;
        private int _currentPage = 1;
        private int _pageSize = 5;
        private int _totalPages = 1;
        private static readonly HttpClient _imgClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

        public ClientMainForm(FoodApiClient apiClient)
        {
            _apiClient = apiClient;
            InitializeComponent();
        }

        private async void ClientMainForm_Load(object sender, EventArgs e)
        {
            cboPageSize.SelectedIndex = 0; // 5
            UpdateUserInfo();
            await LoadDishesAsync();
        }

        private void UpdateUserInfo()
        {
            string username = _apiClient.CurrentUser?.Username ?? "Khách";
            lblWelcome.Text = $"Welcome, {username}";
        }

        private async Task LoadDishesAsync()
        {
            pnlDishes.Controls.Clear();
            lblLoading.Visible = true;
            lblLoading.BringToFront();

            try
            {
                var response = await _apiClient.GetDishesAsync(_myDishesOnly, _currentPage, _pageSize);
                lblLoading.Visible = false;

                _currentPage = response.Pagination.CurrentPage;
                _totalPages = response.Pagination.TotalPages;

                lblPageInfo.Text = $"/ {_totalPages} (Tổng {response.Pagination.Total} món)";
                numPage.Value = Math.Min(Math.Max(_currentPage, 1), Math.Max(_totalPages, 1));
                numPage.Maximum = Math.Max(_totalPages, 1);

                btnPrevPage.Enabled = _currentPage > 1;
                btnNextPage.Enabled = _currentPage < _totalPages;

                if (response.Data == null || response.Data.Count == 0)
                {
                    var lblEmpty = new Label
                    {
                        Text = _myDishesOnly
                            ? "Bạn chưa đóng góp món ăn nào.\nHãy nhấn 'Thêm món ăn' để đóng góp nhé!"
                            : "Không có món ăn nào trong hệ thống.",
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 11, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        Dock = DockStyle.Fill
                    };
                    pnlDishes.Controls.Add(lblEmpty);
                    return;
                }

                pnlDishes.SuspendLayout();
                foreach (var dish in response.Data)
                {
                    pnlDishes.Controls.Add(CreateDishCard(dish));
                }
                pnlDishes.ResumeLayout();
            }
            catch (Exception ex)
            {
                lblLoading.Visible = false;
                MessageBox.Show(this, "Lỗi tải món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Control CreateDishCard(Dish dish)
        {
            // Card dựng theo toạ độ 96 DPI (100%) rồi Scale theo DPI thực ở cuối hàm
            float k = DeviceDpi / 96f;
            var card = new Panel
            {
                Size = new Size((int)(pnlDishes.ClientSize.Width / k) - 25, 95),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(3, 4, 3, 4)
            };

            // Image
            var pic = new PictureBox
            {
                Location = new Point(8, 8),
                Size = new Size(80, 78),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Lavender,
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(pic);
            _ = LoadDishThumbnailAsync(pic, dish.HinhAnh);

            // Name
            var lblName = new Label
            {
                Location = new Point(96, 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.Firebrick,
                Text = dish.TenMonAn
            };
            card.Controls.Add(lblName);

            // Price
            var lblPrice = new Label
            {
                Location = new Point(98, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = dish.Gia > 0 ? Color.DarkGreen : Color.Gray,
                Text = dish.Gia > 0 ? $"Giá: {dish.Gia:N0} VNĐ" : "Giá: Chưa cập nhật"
            };
            card.Controls.Add(lblPrice);

            // Address
            var lblAddress = new Label
            {
                Location = new Point(98, 50),
                Size = new Size(270, 18),
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(64, 64, 64),
                Text = $"Địa chỉ: {dish.DiaChi}",
                AutoEllipsis = true
            };
            card.Controls.Add(lblAddress);

            // Contributor
            var lblContrib = new Label
            {
                Location = new Point(98, 70),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.Gray,
                Text = $"Đóng góp: {dish.NguoiDongGop}"
            };
            card.Controls.Add(lblContrib);

            // Delete button (Only show if this dish belongs to current user)
            string currentUser = _apiClient.CurrentUser?.Username ?? "";
            if (dish.NguoiDongGop.Equals(currentUser, StringComparison.OrdinalIgnoreCase))
            {
                var btnDelete = new Button
                {
                    Text = "Xóa",
                    Location = new Point(card.Width - 75, 30),
                    Size = new Size(65, 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    BackColor = Color.FromArgb(244, 67, 54),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnDelete.FlatAppearance.BorderSize = 0;
                btnDelete.Click += async (s, e) =>
                {
                    var confirm = MessageBox.Show(this, $"Bạn có chắc chắn muốn xóa món '{dish.TenMonAn}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        try
                        {
                            await _apiClient.DeleteDishAsync(dish.Id);
                            MessageBox.Show(this, "Đã xóa món ăn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadDishesAsync();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(this, "Xóa thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                };
                card.Controls.Add(btnDelete);
            }

            card.Scale(new SizeF(k, k));
            return card;
        }

        private async Task LoadDishThumbnailAsync(PictureBox pic, string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                pic.Image = CreateThumbnailPlaceholder();
                return;
            }

            try
            {
                var bytes = await _imgClient.GetByteArrayAsync(url);
                using (var ms = new System.IO.MemoryStream(bytes))
                {
                    pic.Image = Image.FromStream(ms);
                }
            }
            catch
            {
                pic.Image = CreateThumbnailPlaceholder();
            }
        }

        private Image CreateThumbnailPlaceholder()
        {
            var bmp = new Bitmap(80, 78);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightSalmon);
                using (var font = new Font("Segoe UI", 9, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("Món Ăn", font, brush, new RectangleF(0, 0, 80, 78), sf);
                }
            }
            return bmp;
        }

        private async void rdoAll_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoAll.Checked)
            {
                _myDishesOnly = false;
                _currentPage = 1;
                await LoadDishesAsync();
            }
        }

        private async void rdoMyDishes_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoMyDishes.Checked)
            {
                _myDishesOnly = true;
                _currentPage = 1;
                await LoadDishesAsync();
            }
        }

        private async void btnThemMonAn_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddDishForm(_apiClient))
            {
                if (addForm.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadDishesAsync();
                }
            }
        }

        private async void btnEmailSync_Click(object sender, EventArgs e)
        {
            using (var emailForm = new EmailContributionForm(_apiClient))
            {
                emailForm.ShowDialog(this);
                if (emailForm.HasNewDishes)
                {
                    _currentPage = 1;
                    await LoadDishesAsync();
                }
            }
        }

        private async void btnAnGiGio_Click(object sender, EventArgs e)
        {
            btnAnGiGio.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                var pool = await _apiClient.GetAllDishesForRandomAsync(_myDishesOnly);
                if (pool == null || pool.Count == 0)
                {
                    MessageBox.Show(this, "Không có món ăn nào trong danh mục hiện tại để lựa chọn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var dlg = new RandomDishResultForm(pool))
                {
                    dlg.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Lỗi khi lấy danh sách món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAnGiGio.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private async void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await LoadDishesAsync();
            }
        }

        private async void btnNextPage_Click(object sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                await LoadDishesAsync();
            }
        }

        private async void numPage_ValueChanged(object sender, EventArgs e)
        {
            int selected = (int)numPage.Value;
            if (selected != _currentPage && selected >= 1 && selected <= _totalPages)
            {
                _currentPage = selected;
                await LoadDishesAsync();
            }
        }

        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem?.ToString(), out int size))
            {
                _pageSize = size;
                _currentPage = 1;
                await LoadDishesAsync();
            }
        }

        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var res = MessageBox.Show(this, "Bạn có chắc chắn muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _apiClient.Logout();
                DialogResult = DialogResult.Retry; // Return to login
                Close();
            }
        }
    }
}
