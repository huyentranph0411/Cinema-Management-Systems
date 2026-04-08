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
using BusinessLayer;
//using System.Web.UI.WebControls;
namespace PresentationLayer
{
    public partial class FrmDatVe : Form
    {
        List<Button> danhSachGheDangChon = new List<Button>();
        private PhimBL phimBL = new PhimBL();
        private MuaVeBL muaVeBL = new MuaVeBL();
        private decimal tongTien;
        private decimal tienKhachDua=0;
        private decimal tienThua=0;
        private string selectedMovieID;
        private string paymentMethod = "";
        private string paymentName = "";
        private string movieName = "";
        public FrmDatVe(string selectedMovieID)
        {
            InitializeComponent();
            this.selectedMovieID = selectedMovieID;
            string tenPhim = phimBL.LayTenPhim(selectedMovieID);
            lbTenPhim.Text = "Màn hình chiếu - " + tenPhim;

        }
        public FrmDatVe()
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void KhoiTaoGhe()
        {
            List<int> gheDaMua = muaVeBL.LayDanhSachGheDaMua(selectedMovieID);
            Button btn;
            int x, y = 15, kc = 4;
            int count = 1;
            int soHang = 7;
            int soCot = 7;

            for (int i = 0; i < soHang; i++) // duyệt từng hàng
            {
                x = 15;
                for (int j = 0; j < soCot; j++) // duyệt từng ghế trong hàng
                {
                    btn = new Button();
                    btn.Location = new System.Drawing.Point(x + 80 * j, y + 50 * i); // vị trí ghế
                    btn.Name = "btn" + count;
                    btn.Size = new System.Drawing.Size(71, 42);
                    btn.TabIndex = 0;
                    btn.Text = count.ToString();
                    btn.UseVisualStyleBackColor = true;
                    if (gheDaMua.Contains(count))
                    {
                        btn.BackColor = Color.DarkGreen;
                        btn.Enabled = false;
                    }
                    else
                    {
                        btn.BackColor = Color.White;
                        btn.ForeColor = Color.Black;
                    }
                    btn.Click += Btn_Click;
                    pnGhe.Controls.Add(btn);
                    count++;
                    x += kc;
                }
                y += kc;
            }

        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.BackColor == Color.DarkGreen)
            {
                MessageBox.Show("Ghế đã được mua");
                return;
            }
            if (btn.BackColor == Color.White)
            {
                btn.BackColor = Color.LightGreen;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
            }
            var selectedSeats = pnGhe.Controls.OfType<Button>()
              .Where(x => x.BackColor == Color.LightGreen)
              .Select(x => x.Text)
              .ToList();

            lbSoGhe.Text = selectedSeats.Count > 0
                ? string.Join(", ", selectedSeats)
                : "Chưa chọn ghế nào";
            tongTien = selectedSeats.Count * 75m;
            lbTamTinh.Text = selectedSeats.Count > 0
                ? tongTien.ToString("0.000") + " VND"
                : "0 VND";
        }

        private void FrmDatVe_Load(object sender, EventArgs e)
        {
            KhoiTaoGhe();
        }

        private void btChon_Click(object sender, EventArgs e)
        {

        }

        private void btThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(lbSoGhe.Text))
                {
                    MessageBox.Show("Vui lòng chọn phim từ danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                decimal tamTinh = tongTien;
                int soBap = (int)nnrSLBap.Value;
                int soNuoc = (int)nnrSLNuoc.Value;
                int loaiBap = ccbBap.SelectedIndex;
                int loaiNuoc = cbbNuoc.SelectedIndex;


                MessageBox.Show($"Đã chọn {soBap} bắp, {soNuoc} nước.");

                tongTien = muaVeBL.TinhTongTien(tamTinh, soBap, soNuoc, loaiBap, loaiNuoc);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tính tổng tiền: {ex.Message}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            lbTongTien.Text = tongTien.ToString("0.000");
        }

        private void txtTienKhachDua_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void btMua_Click(object sender, EventArgs e)
        {

            var gheDangChon = pnGhe.Controls.OfType<Button>()
                .Where(x => x.BackColor == Color.LightGreen)
                .ToList();

            if (gheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế trước khi mua vé!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FrmThongTinKhachHang frmInfo = new FrmThongTinKhachHang();
            if (frmInfo.ShowDialog() == DialogResult.OK)
            {
                Customers newCustomer = frmInfo.ThongTinKhachHang;

                float giaVeTrenMotGhe = (float)tongTien / gheDangChon.Count;
                float tienKhachDuaMoiGhe = (float)tienKhachDua / gheDangChon.Count;
                float tienThuaMoiGhe = (float)tienThua / gheDangChon.Count;
                movieName = lbTenPhim.Text.Replace("Màn hình chiếu - ", "").Trim(); 
                foreach (var ghe in gheDangChon)
                {
                    var muaVe = new MuaVe
                    {
                        MovieID = selectedMovieID,
                        Title = phimBL.LayTenPhim(selectedMovieID),
                        SeatID = ghe.Text,
                        Price = giaVeTrenMotGhe,
                        GuestMoney = tienKhachDuaMoiGhe,
                        ChangeMoney = tienThuaMoiGhe,
                        Status = "Đã thanh toán",
                        Date = DateTime.Now,
                        CustomerName = newCustomer.CustomerName,
                        CustomerPhone = newCustomer.CustomerPhone,
                        CustomerEmail = newCustomer.CustomerEmail,
                        PaymentMethod = paymentMethod,
                        PaymentName = paymentName,
                        MovieName=movieName
                    };

                    if (!muaVeBL.ThemVe(muaVe))
                    {
                        MessageBox.Show($"Không thể lưu vé cho ghế {ghe.Text}!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                ResetSauKhiMua();
                KhoiTaoGhe();

            }
        }
        private void ResetSauKhiMua()
        {
            lbSoGhe.Text = "";
            lbTamTinh.Text = "0 VND";
            lbTongTien.Text = "0 VND";

            chkTienMat.Checked = false;
            ckbThanhToanDienTu.Checked = false;
            tongTien = 0;
            tienKhachDua = 0;
            tienThua = 0;
            ccbBap.SelectedIndex = -1;
            cbbNuoc.SelectedIndex = -1;
            nnrSLBap.Value = 0;
            nnrSLNuoc.Value = 0;
            foreach (Button btnGhe in pnGhe.Controls.OfType<Button>().Where(x => x.BackColor == Color.LightGreen))
            {
                btnGhe.BackColor = Color.DarkGreen;
                btnGhe.ForeColor = Color.White;
                btnGhe.Enabled = false;
            }
        }
        private void ResetGhe()
        {
            lbSoGhe.Text = "";
            lbTamTinh.Text = "0 VND";
            lbTongTien.Text = "0 VND";

            chkTienMat.Checked = false;
            ckbThanhToanDienTu.Checked = false;
            tongTien = 0;
            tienKhachDua = 0;
            tienThua = 0;
            ccbBap.SelectedIndex = -1;
            cbbNuoc.SelectedIndex = -1;
            nnrSLBap.Value = 0;
            nnrSLNuoc.Value = 0;

            foreach (Button btnGhe in pnGhe.Controls.OfType<Button>().Where(x => x.BackColor == Color.LightGreen))
            {
                btnGhe.BackColor = Color.White;
                btnGhe.ForeColor = Color.Black;

            }
        }
        private void btXoa2_Click(object sender, EventArgs e)
        {
            ResetGhe();
        }

        private void ckbThanhToanDienTu_CheckedChanged(object sender, EventArgs e)
        {

            if (ckbThanhToanDienTu.Checked)
            {
                string tongTienStr = lbTongTien.Text.Replace(" VND", "").Replace(",", "").Trim();
                decimal tongTienDecimal;
                if (decimal.TryParse(tongTienStr, out tongTienDecimal))
                {
                    ViDienTu formVi = new ViDienTu(tongTienDecimal.ToString());
                    formVi.ShowDialog();

                    paymentMethod = "Thanh toán điện tử";
                    paymentName = formVi.ViDuocChon;
                    tienKhachDua = tongTienDecimal;
                    tienThua = 0;
                }
                if (ckbThanhToanDienTu.Checked)
                    ckbThanhToanDienTu.Checked = false;
            }
        }

        private void chkTienMat_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTienMat.Checked)
            {
                string tongTienStr = lbTongTien.Text.Replace(" VND", "").Replace(",", "").Trim();
                FrmThanhToanTienMatcs frmThanhToanTienMat = new FrmThanhToanTienMatcs(tongTienStr);
                frmThanhToanTienMat.ShowDialog();

                paymentMethod = "Thanh toán tiền mặt";
                paymentName = "Tiền mặt";
                tienKhachDua = frmThanhToanTienMat.tienKhachDua;
                tienThua = frmThanhToanTienMat.tienThua;
            }
            if (chkTienMat.Checked)
                chkTienMat.Checked = false;

        }

        private void btHoaDon_Click(object sender, EventArgs e)
        {

            printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(printDocument1_BeginPrint);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }
        private int rowIndex=0;

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int marginLeft = e.MarginBounds.Left;
            int marginTop = e.MarginBounds.Top;
            int lineHeight = 25;
            int currentY = marginTop;
            string tenPhim = lbTenPhim.Text;
            string tenPhimCut = tenPhim.Replace("Màn hình chiếu - ", "").Trim();
            string tenBap = ccbBap.SelectedItem != null ? ccbBap.SelectedItem.ToString() : "Không chọn";
            string tenNuoc = cbbNuoc.SelectedItem != null ? cbbNuoc.SelectedItem.ToString() : "Không chọn";
            int soLuongBap = (int)nnrSLBap.Value;
            int soLuongNuoc = (int)nnrSLNuoc.Value;

            Font titleFont = new Font("Arial", 20, FontStyle.Bold);
            Font headerFont = new Font("Arial", 14, FontStyle.Bold);
            Font regularFont = new Font("Arial", 12);
            Pen linePen = new Pen(Color.Black);

            // In tiêu đề rạp phim
            e.Graphics.DrawString("HAPPIE CINEMA", titleFont, Brushes.DarkGreen, marginLeft + 100, currentY);
            currentY += titleFont.Height + 20;

            // In thông tin phim
            e.Graphics.DrawString("Tên phim: " + tenPhimCut, headerFont, Brushes.Black, marginLeft, currentY);
            currentY += headerFont.Height + 10;

            // In danh sách ghế đã chọn
            e.Graphics.DrawString("Ghế đã mua: " + lbSoGhe.Text, regularFont, Brushes.Black, marginLeft, currentY);
            currentY += regularFont.Height + 10;

            // In tổng tiền
            e.Graphics.DrawString("Tạm tính: " + lbTamTinh.Text, regularFont, Brushes.Black, marginLeft, currentY);
            currentY += regularFont.Height + 10;

            e.Graphics.DrawString("Bắp: " + tenBap + " x" + soLuongBap, regularFont, Brushes.Black, marginLeft, currentY);
            currentY += regularFont.Height + 10;

            e.Graphics.DrawString("Nước: " + tenNuoc + " x" + soLuongNuoc, regularFont, Brushes.Black, marginLeft, currentY);
            currentY += regularFont.Height + 10;

            e.Graphics.DrawString("Tổng tiền: " + lbTongTien.Text, regularFont, Brushes.Black, marginLeft, currentY);
            currentY += regularFont.Height + 10;

            // In thanh toán
            e.Graphics.DrawString("Phương thức thanh toán: " + paymentMethod, regularFont, Brushes.Black, marginLeft, currentY);
            currentY += regularFont.Height + 10;

            if (paymentMethod == "Thanh toán điện tử")
            {
                e.Graphics.DrawString("Ví điện tử: " + paymentName, regularFont, Brushes.Black, marginLeft, currentY);
                currentY += regularFont.Height + 10;
            }

            e.Graphics.DrawString("Tiền khách đưa: " + tienKhachDua.ToString("0.000") + " VND", regularFont, Brushes.Black, marginLeft, currentY);
            currentY += regularFont.Height + 10;

            e.Graphics.DrawString("Tiền thừa: " + tienThua.ToString("0.000") + " VND", regularFont, Brushes.Black, marginLeft, currentY);
            currentY += regularFont.Height + 20;

            // Kẻ đường line ngăn cách
            e.Graphics.DrawLine(linePen, marginLeft, currentY, marginLeft + 500, currentY);
            currentY += 20;

            // In ngày giờ mua vé
            e.Graphics.DrawString("Ngày mua: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), regularFont, Brushes.Black, marginLeft, currentY);
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rowIndex = 0;
        }
    }
}
