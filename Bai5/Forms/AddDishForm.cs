using System;
using System.Drawing;
using System.Windows.Forms;
using Bai5.Models;
using Bai5.Services;

namespace Bai5.Forms
{
    public partial class AddDishForm : Form
    {
        private readonly FoodApiClient _apiClient;

        public AddDishForm(FoodApiClient apiClient)
        {
            _apiClient = apiClient;
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTenMonAn.Clear();
            txtGia.Clear();
            txtDiaChi.Clear();
            txtHinhAnh.Clear();
            txtMoTa.Clear();
            txtTenMonAn.Focus();
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            string tenMon = txtTenMonAn.Text.Trim();
            string giaStr = txtGia.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string hinhAnh = txtHinhAnh.Text.Trim();
            string moTa = txtMoTa.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenMon))
            {
                MessageBox.Show(this, "Vui lòng nhập tên món ăn!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMonAn.Focus();
                return;
            }

            if (!long.TryParse(giaStr, out long gia) || gia < 0)
            {
                MessageBox.Show(this, "Giá món ăn phải là một số nguyên dương hợp lệ!", "Sai định dạng giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGia.Focus();
                return;
            }

            btnThem.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                var req = new AddDishRequest
                {
                    TenMonAn = tenMon,
                    Gia = gia,
                    DiaChi = diaChi,
                    HinhAnh = hinhAnh,
                    MoTa = moTa
                };

                var addedDish = await _apiClient.AddDishAsync(req);
                MessageBox.Show(this, $"Đã thêm món ăn '{addedDish.TenMonAn}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Lỗi khi thêm món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnThem.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
