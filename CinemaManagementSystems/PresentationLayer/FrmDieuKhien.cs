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
    public partial class FrmDieuKhien : Form
    {
        NhanVienBL nhanVienBL=new NhanVienBL();
        MuaVeBL muaveBL=new MuaVeBL();
        PhimBL phimBL = new PhimBL();
        public FrmDieuKhien()
        {
            InitializeComponent();
            displayNhanVien();
            displayTongTien();
            displayPhimCoSan();
            displayPhimCoSanTable();
        }
        private void displayNhanVien()
        {
            lbNhanVien.Text = nhanVienBL.LayTongNhanVien();
        }
        private void displayTongTien()
        {
            decimal tongTien = Convert.ToDecimal(muaveBL.LayTongTien());
            lbTongTien.Text = tongTien.ToString("0.000");
        }
        private void displayPhimCoSan()
        {
            lbPhimCoSan.Text = phimBL.LayTongPhim();
        }
        private void displayPhimCoSanTable()
        {
            dgvPhimCoSan.DataSource=phimBL.LayTatCaPhim();
        }
    }
}
