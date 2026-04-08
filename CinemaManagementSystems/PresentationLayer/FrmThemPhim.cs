using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TransferObject;

namespace PresentationLayer
{
    public partial class FrmThemPhim : Form
    {
        private PhimBL phimBL = new PhimBL();
        private string imagePath = "";
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        public FrmThemPhim()
        {
            InitializeComponent();
            LoadDanhSachPhim();
            txtGiaVe.Text = "75";
            txtSucChua.Text = "49";
        }
        public void LoadDanhSachPhim()
        {
            dgvPhimDaThem.AutoGenerateColumns = true;
            dgvPhimDaThem.DataSource = phimBL.LayTatCaPhim();
        }
        private void FrmThemPhim_Load(object sender, EventArgs e)
        {

        }
        public void xoadulieu()
        {
            txtMaPhim.Text = "";
            txtTenPhim.Text = "";
            txtGiaVe.Text = "75";
            txtTheLoai.Text = "";
            txtSucChua.Text = "49";
            txtThoiLuong.Text = "";
            pictureBox1.Image = null;
            cbbTinhTrang.SelectedIndex = -1;

        }
        private void btXoa_Click(object sender, EventArgs e)
        {
            string maPhim = txtMaPhim.Text.Trim();
            if (string.IsNullOrEmpty(maPhim))
            {
                MessageBox.Show("Chọn phim để xóa!", "Lưu ý");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phim này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                phimBL.XoaPhim(maPhim);
                MessageBox.Show("Xóa phim thành công!", "Thông báo");
                LoadDanhSachPhim();
                xoadulieu();
            }
        }
      
        private void btThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGiaVe.Text) || string.IsNullOrWhiteSpace(txtTenPhim.Text)||string.IsNullOrWhiteSpace(txtSucChua.Text) || string.IsNullOrWhiteSpace(txtTheLoai.Text)|| string.IsNullOrWhiteSpace(txtThoiLuong.Text) )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (phimBL.DaTonTai(txtMaPhim.Text.Trim()))
            {
                MessageBox.Show("Mã phim đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string path = Path.Combine(@"C:\Users\PC\Documents\LT QTHCSDL\HappieCinamaManagementSystem\PresentationLayer\PictureMovie\" + txtMaPhim.Text.Trim() + ".jpg");

            Phim phim = new Phim(
                txtMaPhim.Text.Trim(),
                txtTenPhim.Text.Trim(),
                txtTheLoai.Text.Trim(),
                int.Parse(txtThoiLuong.Text),
                cbbTinhTrang.Text,
                txtSucChua.Text.Trim(),
                decimal.Parse(txtGiaVe.Text.Trim()),
                path
            );

            phimBL.ThemPhim(phim);
            MessageBox.Show("Thêm phim thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachPhim();
            xoadulieu();
        }

        private void dgvPhimDaThem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvPhimDaThem.Rows[e.RowIndex];
                txtMaPhim.Text = row.Cells[0].Value.ToString();
                txtTenPhim.Text = row.Cells[1].Value.ToString();
                txtTheLoai.Text = row.Cells[2].Value.ToString();
                txtThoiLuong.Text = row.Cells[3].Value.ToString();
                cbbTinhTrang.Text = row.Cells[4].Value.ToString();
                txtSucChua.Text = row.Cells[5].Value.ToString();
                txtGiaVe.Text = row.Cells[6].Value.ToString();
                pictureBox1.ImageLocation = row.Cells[7].Value.ToString();
            }
        }
        private void btThemPhim_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.jpg;*.png)|*.jpg;*.png";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                imagePath = dialog.FileName;
                pictureBox1.ImageLocation = imagePath;
            }
            string path = Path.Combine(@"C:\Users\PC\Documents\LT QTHCSDL\HappieCinamaManagementSystem\PresentationLayer\PictureMovie\" + txtMaPhim.Text.Trim() + ".jpg");
            string pathPhim = Path.GetDirectoryName(path);
            if (!Directory.Exists(pathPhim))
            {
                Directory.CreateDirectory(pathPhim);
            }
            File.Copy(pictureBox1.ImageLocation, path, true);
        }

        private void btCapNhat_Click(object sender, EventArgs e)

        {
            string path = Path.Combine(@"C:\Users\PC\Documents\LT QTHCSDL\HappieCinamaManagementSystem\PresentationLayer\PictureMovie\" + txtMaPhim.Text.Trim() + ".jpg");

            Phim phim = new Phim(
                txtMaPhim.Text.Trim(),
                txtTenPhim.Text.Trim(),
                txtTheLoai.Text,
                int.Parse(txtThoiLuong.Text),
                cbbTinhTrang.Text,
                txtSucChua.Text.Trim(),
                decimal.Parse(txtGiaVe.Text.Trim()),
                path
            );

            phimBL.CapNhatPhim(phim);
            MessageBox.Show("Cập nhật phim thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachPhim();
            xoadulieu();
        }

        private void btXoaHet_Click(object sender, EventArgs e)
        {
            xoadulieu();
        }
    }
}
