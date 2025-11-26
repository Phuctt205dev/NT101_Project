using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CryptoolMiniAppProject
{
    public partial class RSAForm : Form
    {
        public RSAForm()
        {
            InitializeComponent();
               TaoButtonCoBan();
        }
        private void TaoButtonCoBan()
        {
            Button btn = new Button();        // Tạo mới button
            btn.Text = "Click Me";            // Chữ hiện trên nút
            btn.Location = new Point(50, 50); // Vị trí (x=50, y=50)
            btn.Size = new Size(120, 40);     // Kích thước
            btn.BackColor = Color.Orange;     // Màu nền (tùy chọn)
            btn.ForeColor = Color.White;      // Màu chữ
            btn.Font = new Font("Arial", 12, FontStyle.Bold);

            // Thêm sự kiện Click
            btn.Click += Btn_Click;

            // Thêm nút vào Form (hoặc vào GroupBox, Panel...)
            this.Controls.Add(btn);           // "this" là Form hiện tại
        }
        private void Btn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn vừa bấm nút đẹp trai!");
        }
    }
}
