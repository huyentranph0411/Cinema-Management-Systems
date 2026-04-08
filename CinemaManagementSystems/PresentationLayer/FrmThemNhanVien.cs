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
using System.Xml.Linq;
using TransferObject;

namespace PresentationLayer
{
    public partial class FrmThemNhanVien : Form
    {
        private NhanVienBL nhanVienBL;
        private int getID = 0;
        public FrmThemNhanVien()
        {
            InitializeComponent();
            nhanVienBL = new NhanVienBL();
            HienThiDanhSach();
        }
        public void XoaThongTin()
        {
            txtTenNguoiDung.Text = "";
            txtMatKhau.Text = "";
            txtChucVu.Text = "";
        }
        public void HienThiDanhSach()
        {
            dgvTatCaNhanVien.DataSource = nhanVienBL.GetNhanViens();
        }
        public bool isEmpty()
        {
            return txtTenNguoiDung.Text == "" || txtMatKhau.Text == "" || txtChucVu.Text == "";
        }
        private void btThem_Click(object sender, EventArgs e)
        {
            if (isEmpty())
            {
                MessageBox.Show("Không được để trống!", "Lưu ý");
                return;
            }

            if (nhanVienBL.KiemTraTonTai(txtTenNguoiDung.Text.Trim()))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!");
                return;
            }

            NhanVien nv = new NhanVien(0, txtTenNguoiDung.Text.Trim(), txtMatKhau.Text.Trim(), txtChucVu.Text.Trim(), DateTime.Today.ToString("yyyy-MM-dd"));
            nhanVienBL.ThemNV(nv);

            MessageBox.Show("Thêm thành công!");
            HienThiDanhSach();
        }

        private void dgvTatCaNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvTatCaNhanVien.Rows[e.RowIndex];
                getID = Convert.ToInt32(row.Cells[0].Value);
                txtTenNguoiDung.Text = row.Cells[1].Value.ToString();
                txtMatKhau.Text = row.Cells[2].Value.ToString();
                txtChucVu.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                MessageBox.Show("Chọn nhân viên để xóa!");
                return;
            }

            nhanVienBL.XoaNV(getID);
            MessageBox.Show("Xóa thành công!");
            HienThiDanhSach();
            XoaThongTin();
        }

        private void btCapNhat_Click(object sender, EventArgs e)
        {
            if (isEmpty())
            {
                MessageBox.Show("Không được để trống!");
                return;
            }

            NhanVien nv = new NhanVien(getID, txtTenNguoiDung.Text.Trim(), txtMatKhau.Text.Trim(), txtChucVu.Text.Trim(), DateTime.Today.ToString("yyyy-MM-dd"));
            nhanVienBL.SuaNV(nv);

            MessageBox.Show("Cập nhật thành công!");
            HienThiDanhSach();
            XoaThongTin();
        }

        private void btXoaHet_Click(object sender, EventArgs e)
        {
            XoaThongTin();
        }
    }
}
