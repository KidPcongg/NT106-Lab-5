using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bai5.Models;

namespace Bai5.Forms
{
    public partial class RandomDishResultForm : Form
    {
        private readonly List<Dish> _pool;
        private readonly Random _rand = new Random();
        private static readonly HttpClient _imgClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

        public Dish SelectedDish { get; private set; }

        public RandomDishResultForm(List<Dish> dishes)
        {
            _pool = dishes ?? new List<Dish>();
            InitializeComponent();
            PickRandomDish();
        }

        private void PickRandomDish()
        {
            if (_pool.Count == 0)
            {
                MessageBox.Show(this, "Không có món ăn nào trong danh mục hiện tại để lựa chọn!", "Danh sách rỗng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            int index = _rand.Next(_pool.Count);
            SelectedDish = _pool[index];
            DisplayDish(SelectedDish);
        }

        private void DisplayDish(Dish dish)
        {
            this.Text = $"Ăn {dish.TenMonAn} đi!!!!";
            lblTenMonAn.Text = dish.TenMonAn;
            lblGia.Text = dish.Gia > 0 ? $"Giá: {dish.Gia:N0} VNĐ" : "Giá: Chưa cập nhật";
            lblDiaChi.Text = $"Địa chỉ: {dish.DiaChi}";
            lblDongGop.Text = $"Đóng góp: {dish.NguoiDongGop}";
            lblMoTa.Text = string.IsNullOrWhiteSpace(dish.MoTa) ? "" : $"Ghi chú: {dish.MoTa}";

            picFood.Image = null;
            _ = LoadImageAsync(dish.HinhAnh);
        }

        private async Task LoadImageAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                picFood.Image = CreatePlaceholderImage();
                return;
            }

            try
            {
                var bytes = await _imgClient.GetByteArrayAsync(url);
                using (var ms = new System.IO.MemoryStream(bytes))
                {
                    picFood.Image = Image.FromStream(ms);
                }
            }
            catch
            {
                picFood.Image = CreatePlaceholderImage();
            }
        }

        private Image CreatePlaceholderImage()
        {
            var bmp = new Bitmap(180, 150);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightSalmon);
                using (var font = new Font("Segoe UI", 12, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("Món Ngon", font, brush, new RectangleF(0, 0, 180, 150), sf);
                }
            }
            return bmp;
        }

        private void btnChonLai_Click(object sender, EventArgs e)
        {
            PickRandomDish();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
