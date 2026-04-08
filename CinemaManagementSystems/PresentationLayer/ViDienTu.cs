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
using QRCoder;

namespace PresentationLayer
{
    public partial class ViDienTu : Form
    {
        private ImageList viImageList = new ImageList();
        MuaVeBL muaVeBL= new MuaVeBL();
        public ViDienTu(string tongTien)
        {
            InitializeComponent();
            txtTongTien.Text = tongTien;
            SetupComboBox();

        }
        public string ViDuocChon
        {
            get { return cbbVi.Text; }
        }
        private void SetupComboBox()
        {
            cbbVi.Items.Clear();
            viImageList.Images.Clear();

            // Setup hình
            viImageList.ImageSize = new Size(32, 32);
            viImageList.Images.Add(Image.FromFile("Thanhtoan/zalopay.jpg"));
            viImageList.Images.Add(Image.FromFile("Thanhtoan/momo.jpg"));
            viImageList.Images.Add(Image.FromFile("Thanhtoan/vnpay.jpg"));

            // Setup ComboBox
            cbbVi.DrawMode = DrawMode.OwnerDrawFixed;
            cbbVi.ItemHeight = 36;
            cbbVi.DropDownStyle = ComboBoxStyle.DropDownList;

            cbbVi.Items.Add("ZaloPay");
            cbbVi.Items.Add("MoMo");
            cbbVi.Items.Add("VNPay");

            cbbVi.DrawItem += (sender, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                {
                    string text = cbbVi.Items[e.Index].ToString();
                    int imageIndex = e.Index;

                    // Vẽ hình
                    if (imageIndex < viImageList.Images.Count)
                        e.Graphics.DrawImage(viImageList.Images[imageIndex], e.Bounds.Left + 2, e.Bounds.Top + 2, 32, 32);

                    // Vẽ chữ
                    e.Graphics.DrawString(text, e.Font, Brushes.Black, e.Bounds.Left + 40, e.Bounds.Top + 10);
                }
                else if (e.Index == -1 && cbbVi.SelectedIndex >= 0) // Item đang được chọn!
                {
                    string text = cbbVi.Text;
                    int imageIndex = cbbVi.SelectedIndex;
                    e.Graphics.DrawImage(viImageList.Images[imageIndex], e.Bounds.Left + 2, e.Bounds.Top + 2, 32, 32);
                    e.Graphics.DrawString(text, cbbVi.Font, Brushes.Black, e.Bounds.Left + 40, e.Bounds.Top + 8);
                }
                e.DrawFocusRectangle();
            };
            cbbVi.SelectedIndexChanged += cbbVi_SelectedIndexChanged;

        }

        private void ViDienTu_Load(object sender, EventArgs e)
        {

        }
        private void ShowQRCodeForWallet(string walletName)
        {
            string paymentInfo = string.Empty;

            switch (walletName)
            {
                case "ZaloPay":
                    paymentInfo = "ZaloPay - Thanh toán qua ZaloPay";
                    break;
                case "MoMo":
                    paymentInfo = "MoMo - Thanh toán qua MoMo";
                    break;
                case "VNPay":
                    paymentInfo = "VNPay - Thanh toán qua VNPay";
                    break;
                default:
                    paymentInfo = "Vui lòng chọn ví!";
                    break;
            }

            // Tạo mã QR từ thông tin thanh toán
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(paymentInfo, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            // Tạo hình ảnh mã QR và gán vào PictureBox
            Bitmap qrCodeImage = qrCode.GetGraphic(20); // Chọn kích thước tỷ lệ mã QR
            picLogo.Image = qrCodeImage; // Gán hình ảnh mã QR vào PictureBox

        }

        private void cbbVi_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedWallet = cbbVi.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(selectedWallet))
            {
                // Hiển thị mã QR tương ứng với ví đã chọn
                ShowQRCodeForWallet(selectedWallet);
            }
        }

        private void btThanhToan_Click(object sender, EventArgs e)
        {
            string vi = cbbVi.SelectedItem?.ToString();
            string ThanhToan = txtTongTien.Text.Trim();

            if (string.IsNullOrEmpty(vi) || string.IsNullOrEmpty(ThanhToan))
            {
                MessageBox.Show("Vui lòng chọn ví và thanh toán!");

                return;
            }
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

        private void btQuayVe_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
