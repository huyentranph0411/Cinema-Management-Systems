using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TransferObject;

namespace PresentationLayer
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }
        private void AddForm(Form form)
        {
            form.TopLevel = false;
            pnMain.Controls.Clear();
            pnMain.Controls.Add(form);
            form.Dock = DockStyle.Fill;
            form.Show();
        }

        private void btBangDieuKhien_Click(object sender, EventArgs e)
        {
            FrmDieuKhien frmDieuKhien= new FrmDieuKhien();
            AddForm(frmDieuKhien);
        }

        private void btThemNhanVien_Click(object sender, EventArgs e)
        {
            FrmThemNhanVien frmThemNhanVien= new FrmThemNhanVien();
            AddForm(frmThemNhanVien);
        }

        private void btThemSanPham_Click(object sender, EventArgs e)
        {
            FrmThemPhim frmThemPhim= new FrmThemPhim();
            AddForm(frmThemPhim);
        }

        private void btDangXuat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            FrmDangNhap frmdangNhap = new FrmDangNhap();
            frmdangNhap.Show();
            this.Close();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            Application.Exit();
        }

        private void btThongTinKH_Click(object sender, EventArgs e)
        {
            FrmCustomers frmcus = new FrmCustomers();
            AddForm(frmcus);
        }

        private void btBCDoanhThu_Click(object sender, EventArgs e)
        {
            FrmBaoCao frmreport = new FrmBaoCao();
            AddForm(frmreport);
        }
    }
}
