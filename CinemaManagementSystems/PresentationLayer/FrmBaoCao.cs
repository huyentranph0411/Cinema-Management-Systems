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

namespace PresentationLayer
{
    public partial class FrmBaoCao : Form
    {
        private MuaVeBL muaVeBL;
        public FrmBaoCao()
        {
            InitializeComponent();
            muaVeBL = new MuaVeBL();
            HienThiDanhSach();
        }
        public void HienThiDanhSach()
        {
            dgvDsachBuyTicket.DataSource = muaVeBL.GetBuyTickets();
        }
        

        private void dgvDsachBuyTicket_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int marginLeft = e.MarginBounds.Left;
            int marginTop = e.MarginBounds.Top;
            int lineHeight = 25;
            int currentY = marginTop;

            Font titleFont = new Font("Arial", 20, FontStyle.Bold);
            Font headerFont = new Font("Arial", 14, FontStyle.Bold);
            Font regularFont = new Font("Arial", 12);
            Pen linePen = new Pen(Color.Black);

            e.Graphics.DrawString("BÁO CÁO DOANH THU", titleFont, Brushes.DarkGreen, marginLeft + 100, currentY);
            currentY += titleFont.Height + 20;

            // Vẽ tiêu đề cột
            e.Graphics.DrawString("Tên Phim", headerFont, Brushes.Black, marginLeft, currentY);
            e.Graphics.DrawString("Mã Ghế", headerFont, Brushes.Black, marginLeft + 300, currentY);
            e.Graphics.DrawString("Giá Vé", headerFont, Brushes.Black, marginLeft + 500, currentY);
            currentY += headerFont.Height + 10;

            e.Graphics.DrawLine(linePen, marginLeft, currentY, e.MarginBounds.Right, currentY);
            currentY += 10;

            // Lấy tên phim cần in
            string tenPhimCanIn = txtTenPhim.Text.Trim();
            decimal tongTien = 0; // Khởi tạo biến tổng tiền

            foreach (DataGridViewRow row in dgvDsachBuyTicket.Rows)
            {
                if (row.IsNewRow) continue; // Bỏ dòng trắng cuối

                string tenPhim = row.Cells["MovieName"].Value?.ToString();
                if (tenPhim != tenPhimCanIn) continue; // Chỉ in đúng phim cần in

                string seat = row.Cells["SeatID"].Value?.ToString();
                string giaVeStr = row.Cells["Price"].Value?.ToString();
                decimal giaVe = 0;
                decimal.TryParse(giaVeStr, out giaVe);

                // Vẽ thông tin vé
                e.Graphics.DrawString(tenPhim, regularFont, Brushes.Black, marginLeft, currentY);
                e.Graphics.DrawString(seat, regularFont, Brushes.Black, marginLeft + 300, currentY);
                e.Graphics.DrawString(giaVe.ToString("0.000") + " VNĐ", regularFont, Brushes.Black, marginLeft + 500, currentY);

                tongTien += giaVe; // Cộng dồn giá vé

                currentY += lineHeight;
            }

            // Sau khi in hết vé -> in dòng tổng tiền
            currentY += 10; // Thêm khoảng trống
            e.Graphics.DrawLine(linePen, marginLeft, currentY, e.MarginBounds.Right, currentY);
            currentY += 10;

            e.Graphics.DrawString("TỔNG TIỀN: ", headerFont, Brushes.Black, marginLeft + 300, currentY);
            e.Graphics.DrawString(tongTien.ToString("0.000") + " VNĐ", headerFont, Brushes.Black, marginLeft + 500, currentY);
        }
        private int rowIndex = 0;
        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rowIndex = 0;
        }

        private void btPrint_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(printDocument1_BeginPrint);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
