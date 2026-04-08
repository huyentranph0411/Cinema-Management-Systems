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
    public partial class FrmThanhToanTienMatcs : Form
    {
        public decimal tongTien;
        public decimal tienKhachDua;
        public decimal tienThua;
        public FrmThanhToanTienMatcs(string tongTien)
        {
            InitializeComponent();
            lbTongTien.Text = tongTien;

            if (!decimal.TryParse(tongTien, out this.tongTien))
            {
                MessageBox.Show("Tổng tiền không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tongTien = 0;
            }
        }

        private void btThanhToan_Click(object sender, EventArgs e)
        {
            string tongTien = lbTongTien.Text.Trim();
            lblTrangThai.Text = "Đang xử lý thanh toán...";
            Task.Delay(2000).ContinueWith(_ =>
            {
                this.Invoke(new Action(() =>
                {
                    lblTrangThai.Text = "Thanh toán thành công!";
                    this.Close();

                }));
            });
        }

        private void txtTienKhachDua_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void txtTienKhachDua_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (tongTien==0)
                    {
                        MessageBox.Show("Vui lòng tính tổng tiền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!decimal.TryParse(txtTienKhachDua.Text, out tienKhachDua))
                    {
                        MessageBox.Show("Vui lòng nhập số hợp lệ cho tiền khách đưa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtTienKhachDua.Text = "";
                        return;
                    }

                    if (tienKhachDua >= tongTien)
                    {
                        tienThua = tienKhachDua - tongTien;
                        lbTienThua.Text = tienThua.ToString("0.000");
                    }
                    else
                    {
                        MessageBox.Show("Tiền khách đưa phải lớn hơn hoặc bằng tổng tiền!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tienThua = 0;
                        lbTienThua.Text = "0";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btQuayVe_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
