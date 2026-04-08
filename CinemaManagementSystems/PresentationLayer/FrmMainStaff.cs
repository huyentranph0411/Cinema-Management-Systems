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
    public partial class FrmMainStaff : Form
    {
        public FrmMainStaff()
        {
            InitializeComponent();
        }
        private void AddForm(Form form)
        {
            form.TopLevel = false;
            pnMainStaff.Controls.Clear();
            pnMainStaff.Controls.Add(form);
            form.Dock = DockStyle.Fill;
            form.Show();
        }
        private void btDangXuat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            FrmDangNhap frmdangNhap = new FrmDangNhap();
            frmdangNhap.Show();
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmDieuKhien frmDieuKhien = new FrmDieuKhien();
            AddForm(frmDieuKhien);
        }

        private void btMuaVe_Click_1(object sender, EventArgs e)
        {
            FrmMuaVe frmMuaVe = new FrmMuaVe();
            AddForm(frmMuaVe);
        }

        private void btThongTinKH_Click(object sender, EventArgs e)
        {
            FrmCustomers frmcus = new FrmCustomers();
            AddForm(frmcus);
        }
    }
}
