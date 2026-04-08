using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using TransferObject;


namespace PresentationLayer
{
    public partial class FrmMuaVe : Form
    {
        private PhimBL phimBL = new PhimBL();
        private MuaVeBL muaVeBL = new MuaVeBL();
        private string maPhim;
        private decimal tongTien;
        private decimal tienKhachDua;
        private decimal tienThua;
        public FrmMuaVe()
        {
            InitializeComponent();
            LoadPhim();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {



        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        public void LoadPhim()
        {
            dgvPhimDangChieu.AutoGenerateColumns = true;
            dgvPhimDangChieu.DataSource = phimBL.LayTatCaPhim(); ;
        }

        private void dgvPhimDangChieu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvPhimDangChieu.Rows[e.RowIndex];
                lbMaPhim.Text = row.Cells[0].Value.ToString();
                lbTenPhim.Text = row.Cells[1].Value.ToString();
                lbTheLoai.Text = row.Cells[2].Value.ToString();
                lbthoiluong.Text = row.Cells[3].Value.ToString();
                lbGiaVe.Text = row.Cells[6].Value.ToString();
                pictureBox1.ImageLocation = row.Cells[7].Value.ToString();
            }

        }
   
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbMaPhim.Text))
            {
                MessageBox.Show("Vui lòng chọn phim từ danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lấy mã phim từ label
            maPhim = lbMaPhim.Text.Trim();

            // Gọi form đặt vé, truyền mã phim
            FrmDatVe frmDatVe = new FrmDatVe(maPhim); // đảm bảo FrmDatVe có constructor nhận string
            frmDatVe.ShowDialog();

        }

        private void btMua_Click(object sender, EventArgs e)
        
        {
            
        }

        public void xoaChon()
        {
            lbMaPhim.Text = "";
            lbTenPhim.Text = "";
            lbTheLoai.Text = "";
            lbthoiluong.Text = "";
            lbGiaVe.Text = "";
            pictureBox1.ImageLocation = "";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            xoaChon();
        }
       

        private void btXoa2_Click(object sender, EventArgs e)
        {
            xoaChon();
        }
        private void btHoaDon_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(printDocument1_BeginPrint);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }
        private int rowIndex = 0;

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //float y = 0;
            //int count = 0;
            //int caoCot = 120;
            //int leTren = 10;
            //int leBang = 10;
            //Font font = new Font("Times New Roman", 12);
            //Font inDam = new Font("Times New Roman", 12, FontStyle.Bold);
            //Font fontTren = new Font("Times New Roman", 20, FontStyle.Bold);
            //Font Fontlabel = new Font("Times New Roman", 14, FontStyle.Bold);
            //float le = e.MarginBounds.Top;
            //StringFormat alignGiua = new StringFormat();
            //alignGiua.Alignment = StringAlignment.Center;
            //alignGiua.LineAlignment = StringAlignment.Center;
            //string headerText = "HAPPIE CINEMA";
            //y = (le + count + fontTren.GetHeight(e.Graphics) + leTren);
            //e.Graphics.DrawString(headerText, fontTren, Brushes.Black, e.MarginBounds.Left + (dgvPhimDangChieu.Columns.Count / 6) * caoCot, y, alignGiua);
            //count++;
            //y += leBang;
            //string[] header = { "Mã phim", "Tên phim", "Thể loại", "Giá" };
            //for (int i = 0; i < header.Length; i++)
            //{
            //    y = le + count * inDam.GetHeight(e.Graphics) + leBang;
            //    e.Graphics.DrawString(header[i], inDam, Brushes.Black, e.MarginBounds.Left + i * caoCot, y, alignGiua);
            //}
            //count++;
            //float rSpace = e.MarginBounds.Bottom - y;
            //while (rowIndex < dgvPhimDangChieu.Rows.Count)
            //{
            //    DataGridViewRow row = dgvPhimDangChieu.Rows[rowIndex];
            //    for (int a = 0; a < dgvPhimDangChieu.Columns.Count - 7; a++)
            //    {
            //        object cellValue = row.Cells[a].Value;
            //        string cell = (cellValue != null) ? cellValue.ToString() : string.Empty;
            //        y = le + count * font.GetHeight(e.Graphics) + leBang;
            //        e.Graphics.DrawString(cell, font, Brushes.Black, e.MarginBounds.Left + a * caoCot, y, alignGiua);
            //    }
            //    count++;
            //    rowIndex++;
            //    if (y + font.GetHeight(e.Graphics) > e.MarginBounds.Bottom)
            //    {
            //        e.HasMorePages = true;
            //        return;
            //    }
            //    int leLable = (int)Math.Min(rSpace, 200);
            //    DateTime today = DateTime.Now;
            //    float labelX = e.MarginBounds.Right - e.Graphics.MeasureString("-----------------------", Fontlabel).Width;
            //    y = e.MarginBounds.Bottom - leLable - Fontlabel.GetHeight(e.Graphics);
            //    e.Graphics.DrawString("Tổng tiền:\t" + tongTien.ToString("0.000") + "\nTiền khách đưa:\t" +
            //        txtTienKhachDua.Text + "\n\t\t=======\nTiền thừa:\t" + lbTienThua.Text, Fontlabel, Brushes.Black, labelX, y);
            //    leLable = (int)Math.Min(rSpace, -40);
            //    string labelText = today.ToString();
            //    y = e.MarginBounds.Bottom - leLable - Fontlabel.GetHeight(e.Graphics);
            //    e.Graphics.DrawString(labelText, Fontlabel, Brushes.Black, e.MarginBounds.Right - e.Graphics.MeasureString("----------", Fontlabel).Width, y);

            //}
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rowIndex = 0;
        }

        private void FrmMuaVe_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
