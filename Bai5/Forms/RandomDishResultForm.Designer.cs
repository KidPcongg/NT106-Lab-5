namespace Bai5.Forms
{
    partial class RandomDishResultForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picFood;
        private System.Windows.Forms.Label lblTenMonAn;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.Label lblDongGop;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Button btnChonLai;
        private System.Windows.Forms.Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picFood = new System.Windows.Forms.PictureBox();
            this.lblTenMonAn = new System.Windows.Forms.Label();
            this.lblGia = new System.Windows.Forms.Label();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.lblDongGop = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.btnChonLai = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picFood)).BeginInit();
            this.SuspendLayout();
            // 
            // picFood
            // 
            this.picFood.BackColor = System.Drawing.Color.Gainsboro;
            this.picFood.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFood.Location = new System.Drawing.Point(20, 20);
            this.picFood.Name = "picFood";
            this.picFood.Size = new System.Drawing.Size(180, 150);
            this.picFood.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFood.TabIndex = 0;
            this.picFood.TabStop = false;
            // 
            // lblTenMonAn
            // 
            this.lblTenMonAn.AutoSize = true;
            this.lblTenMonAn.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTenMonAn.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTenMonAn.Location = new System.Drawing.Point(215, 20);
            this.lblTenMonAn.Name = "lblTenMonAn";
            this.lblTenMonAn.Size = new System.Drawing.Size(134, 30);
            this.lblTenMonAn.TabIndex = 1;
            this.lblTenMonAn.Text = "Tên Món Ăn";
            // 
            // lblGia
            // 
            this.lblGia.AutoSize = true;
            this.lblGia.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGia.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblGia.Location = new System.Drawing.Point(216, 60);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(89, 19);
            this.lblGia.TabIndex = 2;
            this.lblGia.Text = "Giá: 35.000đ";
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDiaChi.Location = new System.Drawing.Point(216, 88);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(260, 36);
            this.lblDiaChi.TabIndex = 3;
            this.lblDiaChi.Text = "Địa chỉ: 123 - ABC - DEF";
            // 
            // lblDongGop
            // 
            this.lblDongGop.AutoSize = true;
            this.lblDongGop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblDongGop.ForeColor = System.Drawing.Color.DimGray;
            this.lblDongGop.Location = new System.Drawing.Point(216, 128);
            this.lblDongGop.Name = "lblDongGop";
            this.lblDongGop.Size = new System.Drawing.Size(110, 15);
            this.lblDongGop.TabIndex = 4;
            this.lblDongGop.Text = "Đóng góp: baonv";
            // 
            // lblMoTa
            // 
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMoTa.ForeColor = System.Drawing.Color.Black;
            this.lblMoTa.Location = new System.Drawing.Point(20, 185);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(455, 45);
            this.lblMoTa.TabIndex = 5;
            this.lblMoTa.Text = "Ghi chú món ăn...";
            // 
            // btnChonLai
            // 
            this.btnChonLai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnChonLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonLai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnChonLai.Location = new System.Drawing.Point(240, 240);
            this.btnChonLai.Name = "btnChonLai";
            this.btnChonLai.Size = new System.Drawing.Size(130, 35);
            this.btnChonLai.TabIndex = 6;
            this.btnChonLai.Text = "Chọn Lại";
            this.btnChonLai.UseVisualStyleBackColor = false;
            this.btnChonLai.Click += new System.EventHandler(this.btnChonLai_Click);
            // 
            // btnDong
            // 
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDong.Location = new System.Drawing.Point(380, 240);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(95, 35);
            this.btnDong.TabIndex = 7;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // RandomDishResultForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(495, 290);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnChonLai);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.lblDongGop);
            this.Controls.Add(this.lblDiaChi);
            this.Controls.Add(this.lblGia);
            this.Controls.Add(this.lblTenMonAn);
            this.Controls.Add(this.picFood);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RandomDishResultForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ăn gì đi!!!!";
            ((System.ComponentModel.ISupportInitialize)(this.picFood)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
