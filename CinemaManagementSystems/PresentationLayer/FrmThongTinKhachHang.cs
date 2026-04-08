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
    public partial class FrmThongTinKhachHang : Form
    {
        private ThongTinKHBL thongTinKHBL=new ThongTinKHBL();
        
        public Customers ThongTinKhachHang { get; private set; }
        public FrmThongTinKhachHang()
        {
            InitializeComponent();
        }

        private void FrmThongTinKhachHang_Load(object sender, EventArgs e)
        {

        }

        private void btThem_Click(object sender, EventArgs e)
        {
            Customers cus = new Customers(
               txtMaKH.Text.Trim(),
              txtTenKH.Text.Trim(),
              txtSDT.Text.Trim(),
              txtEmail.Text.Trim()
           );

            if (thongTinKHBL.ThemKhachHang(cus))
            {
                ThongTinKhachHang = cus; 
                MessageBox.Show("Bạn đã đặt vé thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

        }

        private void btMail_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();  
            FrmMail frmMail = new FrmMail(email); 
            frmMail.ShowDialog();
        }
    }
}
