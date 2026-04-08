using BusinessLayer;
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
    public partial class FrmDangKy : Form
    {
        private LoginBL loginBL = new LoginBL();
        public FrmDangKy()
        {
            InitializeComponent();
        }

        private void lbDangNhapNgay_Click(object sender, EventArgs e)
        {
            FrmDangNhap frmDangNhap = new FrmDangNhap();
            frmDangNhap.Show();
            this.Close();
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn có chắc chắn muốn thoát?","Thông báo",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            FrmWelcome frmWelcome = new FrmWelcome();
            frmWelcome.Show();
            this.Close();
        }

        private void btDangKy_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text == "" || txtMatKhau.Text == "" || txtNhapLaiMauKhau.Text == "")
            {
                MessageBox.Show("Không được để trống", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtMatKhau.Text.Length < 8)
            {
                MessageBox.Show("Password phải từ 8 ký tự trở lên", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtMatKhau.Text != txtNhapLaiMauKhau.Text)
            {
                MessageBox.Show("Mật khẩu nhập lại chưa chính xác", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (loginBL.KiemTraTonTai(txtTenDangNhap.Text.Trim()))
            {
                MessageBox.Show("Tài khoản đã tồn tại!", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Account acc = new Account(
                txtTenDangNhap.Text.Trim(),
               txtMatKhau.Text.Trim(),"staff",
               
                DateTime.Today.ToString("yyyy-MM-dd")
            );

            if (loginBL.Register(acc))
            {
                MessageBox.Show("Bạn đã đăng ký tài khoản thành công", "Chúc mừng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new FrmDangNhap().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Đăng ký thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chbHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = chbHienMatKhau.Checked ? '\0' : '*';
            txtNhapLaiMauKhau.PasswordChar = chbHienMatKhau.Checked ? '\0' : '*';
        }

        private void txtNhapLaiMauKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btDangKy.PerformClick(); // Gọi sự kiện click của button đăng ky
            }
        }
    }
 }

