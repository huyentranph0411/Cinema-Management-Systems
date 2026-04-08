using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class FrmBannner : Form
    {
        List<Image> danhSachAnh = new List<Image>();
        int chiSoHienTai = 0;
       
        private int thoiGianChayForm = 6; 
        public FrmBannner()
        {
            InitializeComponent();
        }

        private void FrmBannner_Load(object sender, EventArgs e)
        {
            // Load ảnh vào danh sách
            danhSachAnh.Add(Image.FromFile("Phim/latmat8.jpg"));
            danhSachAnh.Add(Image.FromFile("Phim/thamtuKien.jpg"));
            danhSachAnh.Add(Image.FromFile("Phim/bamatlatkeo.jpg"));
            danhSachAnh.Add(Image.FromFile("Phim/shin.jpg"));
            danhSachAnh.Add(Image.FromFile("Phim/luoihaituthan.jpg"));
            danhSachAnh.Add(Image.FromFile("Phim/nhiemvubatkhathi.jpg"));

            // Hiển thị ảnh đầu tiên
            pictureBox2.Image = danhSachAnh[0];
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            timerHinh.Start();
            timerForm.Start();
          
        }

        private void timerForm_Tick(object sender, EventArgs e)
        {
            thoiGianChayForm--;

            if (thoiGianChayForm <= 0)
            {
                timerForm.Stop();
                timerHinh.Stop();

                FrmWelcome frmWelcome = new FrmWelcome();
                frmWelcome.Show();
                this.Hide();
            }
        }

        private void timerHinh_Tick(object sender, EventArgs e)
        {
            chiSoHienTai = (chiSoHienTai + 1) % danhSachAnh.Count;
            pictureBox2.Image = danhSachAnh[chiSoHienTai];
        }
    }
}
