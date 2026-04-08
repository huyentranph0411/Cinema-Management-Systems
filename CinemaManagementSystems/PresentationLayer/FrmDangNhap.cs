using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TransferObject;

namespace PresentationLayer
{
    public partial class FrmDangNhap : Form
    {
     
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void lbDangKyNgay_Click(object sender, EventArgs e)
        {
            FrmDangKy frmDangKy = new FrmDangKy();
            frmDangKy.Show();
            this.Close();
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            FrmWelcome frmWelcome = new FrmWelcome();
            frmWelcome.Show();
            this.Close();
        }

        private void chbHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = chbHienMatKhau.Checked ? '\0' : '*';
        }

        private void btDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text;

            Account acc = new Account(username, password);
            Account result = null;

            try
            {
                result = new LoginBL().Login(acc);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            if (result != null)
            {
                this.Hide();

                if (result.Role == "admin")
                {
                    FrmMain frmMain = new FrmMain();
                    frmMain.ShowDialog();
                }
                else if (result.Role == "staff")
                {
                    FrmMainStaff frmStaff = new FrmMainStaff();
                    frmStaff.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Không xác định được quyền truy cập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                this.Show();
            }
            else
            {
                string msg = "Tên đăng nhập hoặc mật khẩu không đúng!";
                DialogResult resultMsg = MessageBox.Show(msg, "Login", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (resultMsg == DialogResult.Cancel)
                {
                    Application.Exit();
                }
                else
                {
                    txtTenDangNhap.Focus();
                }
            }
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btDangNhap.PerformClick(); // Gọi sự kiện click của button đăng nhập
            }
        }
    }
}
