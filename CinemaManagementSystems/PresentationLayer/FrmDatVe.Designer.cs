namespace PresentationLayer
{
    partial class FrmDatVe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDatVe));
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkTienMat = new System.Windows.Forms.CheckBox();
            this.ckbThanhToanDienTu = new System.Windows.Forms.CheckBox();
            this.btThanhToan = new Guna.UI2.WinForms.Guna2Button();
            this.btXoa2 = new System.Windows.Forms.Button();
            this.btHoaDon = new System.Windows.Forms.Button();
            this.btMua = new System.Windows.Forms.Button();
            this.lbTongTien = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.nnrSLNuoc = new System.Windows.Forms.NumericUpDown();
            this.nnrSLBap = new System.Windows.Forms.NumericUpDown();
            this.cbbNuoc = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.ccbBap = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.panelTitle = new System.Windows.Forms.Panel();
            this.lbTenPhim = new System.Windows.Forms.Label();
            this.pnGhe = new System.Windows.Forms.Panel();
            this.panelGheDaChon = new System.Windows.Forms.Panel();
            this.lbTamTinh = new System.Windows.Forms.Label();
            this.lb = new System.Windows.Forms.Label();
            this.lbSoGhe = new System.Windows.Forms.Label();
            this.lbGheDaChon = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nnrSLNuoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nnrSLBap)).BeginInit();
            this.panelTitle.SuspendLayout();
            this.panelGheDaChon.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.chkTienMat);
            this.panel1.Controls.Add(this.ckbThanhToanDienTu);
            this.panel1.Controls.Add(this.btThanhToan);
            this.panel1.Controls.Add(this.btXoa2);
            this.panel1.Controls.Add(this.btHoaDon);
            this.panel1.Controls.Add(this.btMua);
            this.panel1.Controls.Add(this.lbTongTien);
            this.panel1.Controls.Add(this.label18);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.nnrSLNuoc);
            this.panel1.Controls.Add(this.nnrSLBap);
            this.panel1.Controls.Add(this.cbbNuoc);
            this.panel1.Controls.Add(this.label16);
            this.panel1.Controls.Add(this.ccbBap);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(811, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(304, 612);
            this.panel1.TabIndex = 0;
            // 
            // chkTienMat
            // 
            this.chkTienMat.AutoSize = true;
            this.chkTienMat.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTienMat.Location = new System.Drawing.Point(14, 367);
            this.chkTienMat.Name = "chkTienMat";
            this.chkTienMat.Size = new System.Drawing.Size(185, 26);
            this.chkTienMat.TabIndex = 29;
            this.chkTienMat.Text = "Thanh toán tiền mặt";
            this.chkTienMat.UseVisualStyleBackColor = true;
            this.chkTienMat.CheckedChanged += new System.EventHandler(this.chkTienMat_CheckedChanged);
            // 
            // ckbThanhToanDienTu
            // 
            this.ckbThanhToanDienTu.AutoSize = true;
            this.ckbThanhToanDienTu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbThanhToanDienTu.Location = new System.Drawing.Point(14, 402);
            this.ckbThanhToanDienTu.Name = "ckbThanhToanDienTu";
            this.ckbThanhToanDienTu.Size = new System.Drawing.Size(178, 26);
            this.ckbThanhToanDienTu.TabIndex = 28;
            this.ckbThanhToanDienTu.Text = "Thanh toán điện tử";
            this.ckbThanhToanDienTu.UseVisualStyleBackColor = true;
            this.ckbThanhToanDienTu.CheckedChanged += new System.EventHandler(this.ckbThanhToanDienTu_CheckedChanged);
            // 
            // btThanhToan
            // 
            this.btThanhToan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btThanhToan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btThanhToan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btThanhToan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btThanhToan.FillColor = System.Drawing.Color.DarkGreen;
            this.btThanhToan.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThanhToan.ForeColor = System.Drawing.Color.White;
            this.btThanhToan.Location = new System.Drawing.Point(-15, 246);
            this.btThanhToan.Name = "btThanhToan";
            this.btThanhToan.Size = new System.Drawing.Size(354, 43);
            this.btThanhToan.TabIndex = 27;
            this.btThanhToan.Text = "THANH TOÁN";
            this.btThanhToan.Click += new System.EventHandler(this.btThanhToan_Click);
            // 
            // btXoa2
            // 
            this.btXoa2.BackColor = System.Drawing.Color.DarkGreen;
            this.btXoa2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btXoa2.ForeColor = System.Drawing.Color.White;
            this.btXoa2.Location = new System.Drawing.Point(36, 557);
            this.btXoa2.Margin = new System.Windows.Forms.Padding(4);
            this.btXoa2.Name = "btXoa2";
            this.btXoa2.Size = new System.Drawing.Size(235, 45);
            this.btXoa2.TabIndex = 13;
            this.btXoa2.Text = "Xóa";
            this.btXoa2.UseVisualStyleBackColor = false;
            this.btXoa2.Click += new System.EventHandler(this.btXoa2_Click);
            // 
            // btHoaDon
            // 
            this.btHoaDon.BackColor = System.Drawing.Color.DarkGreen;
            this.btHoaDon.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btHoaDon.ForeColor = System.Drawing.Color.White;
            this.btHoaDon.Location = new System.Drawing.Point(36, 453);
            this.btHoaDon.Margin = new System.Windows.Forms.Padding(4);
            this.btHoaDon.Name = "btHoaDon";
            this.btHoaDon.Size = new System.Drawing.Size(235, 45);
            this.btHoaDon.TabIndex = 14;
            this.btHoaDon.Text = "Tạm tính";
            this.btHoaDon.UseVisualStyleBackColor = false;
            this.btHoaDon.Click += new System.EventHandler(this.btHoaDon_Click);
            // 
            // btMua
            // 
            this.btMua.BackColor = System.Drawing.Color.DarkGreen;
            this.btMua.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btMua.ForeColor = System.Drawing.Color.White;
            this.btMua.Location = new System.Drawing.Point(36, 505);
            this.btMua.Margin = new System.Windows.Forms.Padding(4);
            this.btMua.Name = "btMua";
            this.btMua.Size = new System.Drawing.Size(235, 45);
            this.btMua.TabIndex = 15;
            this.btMua.Text = "Mua";
            this.btMua.UseVisualStyleBackColor = false;
            this.btMua.Click += new System.EventHandler(this.btMua_Click);
            // 
            // lbTongTien
            // 
            this.lbTongTien.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbTongTien.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTongTien.Location = new System.Drawing.Point(153, 313);
            this.lbTongTien.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTongTien.Name = "lbTongTien";
            this.lbTongTien.Size = new System.Drawing.Size(148, 23);
            this.lbTongTien.TabIndex = 23;
            this.lbTongTien.Text = "0";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(10, 319);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(90, 22);
            this.label18.TabIndex = 25;
            this.label18.Text = "Tổng tiền:";
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.DarkGreen;
            this.label12.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(-4, -2);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(306, 43);
            this.label12.TabIndex = 20;
            this.label12.Text = "BẮP VÀ NƯỚC";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nnrSLNuoc
            // 
            this.nnrSLNuoc.Location = new System.Drawing.Point(144, 206);
            this.nnrSLNuoc.Margin = new System.Windows.Forms.Padding(4);
            this.nnrSLNuoc.Name = "nnrSLNuoc";
            this.nnrSLNuoc.Size = new System.Drawing.Size(152, 22);
            this.nnrSLNuoc.TabIndex = 19;
            // 
            // nnrSLBap
            // 
            this.nnrSLBap.Location = new System.Drawing.Point(144, 119);
            this.nnrSLBap.Margin = new System.Windows.Forms.Padding(4);
            this.nnrSLBap.Name = "nnrSLBap";
            this.nnrSLBap.Size = new System.Drawing.Size(152, 22);
            this.nnrSLBap.TabIndex = 18;
            // 
            // cbbNuoc
            // 
            this.cbbNuoc.FormattingEnabled = true;
            this.cbbNuoc.Items.AddRange(new object[] {
            "Coca Cola",
            "7up",
            "Nước Cam",
            "Nước suối ",
            "Không"});
            this.cbbNuoc.Location = new System.Drawing.Point(144, 162);
            this.cbbNuoc.Margin = new System.Windows.Forms.Padding(4);
            this.cbbNuoc.Name = "cbbNuoc";
            this.cbbNuoc.Size = new System.Drawing.Size(152, 24);
            this.cbbNuoc.TabIndex = 17;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(6, 206);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(133, 22);
            this.label16.TabIndex = 10;
            this.label16.Text = "Số lượng nước:\r\n";
            // 
            // ccbBap
            // 
            this.ccbBap.FormattingEnabled = true;
            this.ccbBap.Items.AddRange(new object[] {
            "Truyền thống ",
            "Caramel",
            "Phô mai",
            "Không"});
            this.ccbBap.Location = new System.Drawing.Point(144, 77);
            this.ccbBap.Margin = new System.Windows.Forms.Padding(4);
            this.ccbBap.Name = "ccbBap";
            this.ccbBap.Size = new System.Drawing.Size(152, 24);
            this.ccbBap.TabIndex = 16;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(10, 117);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(122, 44);
            this.label14.TabIndex = 9;
            this.label14.Text = "Số lượng bắp:\r\n\r\n";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(10, 161);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(61, 22);
            this.label15.TabIndex = 11;
            this.label15.Text = "Nước:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(10, 79);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(48, 22);
            this.label13.TabIndex = 8;
            this.label13.Text = "Bắp:";
            // 
            // panelTitle
            // 
            this.panelTitle.Controls.Add(this.lbTenPhim);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(0, 0);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(811, 43);
            this.panelTitle.TabIndex = 1;
            // 
            // lbTenPhim
            // 
            this.lbTenPhim.AutoSize = true;
            this.lbTenPhim.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTenPhim.ForeColor = System.Drawing.Color.DarkGreen;
            this.lbTenPhim.Location = new System.Drawing.Point(176, 11);
            this.lbTenPhim.Name = "lbTenPhim";
            this.lbTenPhim.Size = new System.Drawing.Size(260, 32);
            this.lbTenPhim.TabIndex = 0;
            this.lbTenPhim.Text = "MÀN HÌNH CHIẾU";
            // 
            // pnGhe
            // 
            this.pnGhe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnGhe.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.pnGhe.Location = new System.Drawing.Point(0, 43);
            this.pnGhe.Name = "pnGhe";
            this.pnGhe.Size = new System.Drawing.Size(811, 489);
            this.pnGhe.TabIndex = 3;
            // 
            // panelGheDaChon
            // 
            this.panelGheDaChon.Controls.Add(this.lbTamTinh);
            this.panelGheDaChon.Controls.Add(this.lb);
            this.panelGheDaChon.Controls.Add(this.lbSoGhe);
            this.panelGheDaChon.Controls.Add(this.lbGheDaChon);
            this.panelGheDaChon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelGheDaChon.Location = new System.Drawing.Point(0, 532);
            this.panelGheDaChon.Name = "panelGheDaChon";
            this.panelGheDaChon.Size = new System.Drawing.Size(811, 80);
            this.panelGheDaChon.TabIndex = 2;
            // 
            // lbTamTinh
            // 
            this.lbTamTinh.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbTamTinh.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTamTinh.ForeColor = System.Drawing.Color.DarkGreen;
            this.lbTamTinh.Location = new System.Drawing.Point(182, 46);
            this.lbTamTinh.Name = "lbTamTinh";
            this.lbTamTinh.Size = new System.Drawing.Size(374, 26);
            this.lbTamTinh.TabIndex = 1;
            // 
            // lb
            // 
            this.lb.AutoSize = true;
            this.lb.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb.ForeColor = System.Drawing.Color.DarkGreen;
            this.lb.Location = new System.Drawing.Point(20, 46);
            this.lb.Name = "lb";
            this.lb.Size = new System.Drawing.Size(98, 23);
            this.lb.TabIndex = 2;
            this.lb.Text = "Tạm tính: ";
            // 
            // lbSoGhe
            // 
            this.lbSoGhe.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbSoGhe.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSoGhe.ForeColor = System.Drawing.Color.DarkGreen;
            this.lbSoGhe.Location = new System.Drawing.Point(182, 12);
            this.lbSoGhe.Name = "lbSoGhe";
            this.lbSoGhe.Size = new System.Drawing.Size(374, 26);
            this.lbSoGhe.TabIndex = 0;
            this.lbSoGhe.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbGheDaChon
            // 
            this.lbGheDaChon.AutoSize = true;
            this.lbGheDaChon.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGheDaChon.ForeColor = System.Drawing.Color.DarkGreen;
            this.lbGheDaChon.Location = new System.Drawing.Point(20, 12);
            this.lbGheDaChon.Name = "lbGheDaChon";
            this.lbGheDaChon.Size = new System.Drawing.Size(131, 23);
            this.lbGheDaChon.TabIndex = 0;
            this.lbGheDaChon.Text = "Ghế Đã Chọn:";
            this.lbGheDaChon.Click += new System.EventHandler(this.label1_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.printDocument1_BeginPrint);
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // FrmDatVe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1115, 612);
            this.Controls.Add(this.pnGhe);
            this.Controls.Add(this.panelGheDaChon);
            this.Controls.Add(this.panelTitle);
            this.Controls.Add(this.panel1);
            this.Name = "FrmDatVe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmDatVe";
            this.Load += new System.EventHandler(this.FrmDatVe_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nnrSLNuoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nnrSLBap)).EndInit();
            this.panelTitle.ResumeLayout(false);
            this.panelTitle.PerformLayout();
            this.panelGheDaChon.ResumeLayout(false);
            this.panelGheDaChon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btThanhToan;
        private System.Windows.Forms.Button btXoa2;
        private System.Windows.Forms.Button btHoaDon;
        private System.Windows.Forms.Button btMua;
        private System.Windows.Forms.Label lbTongTien;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown nnrSLNuoc;
        private System.Windows.Forms.NumericUpDown nnrSLBap;
        private System.Windows.Forms.ComboBox cbbNuoc;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox ccbBap;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Panel pnGhe;
        private System.Windows.Forms.Panel panelGheDaChon;
        private System.Windows.Forms.Label lbGheDaChon;
        private System.Windows.Forms.Label lbSoGhe;
        private System.Windows.Forms.Label lbTamTinh;
        private System.Windows.Forms.Label lb;
        private System.Windows.Forms.Label lbTenPhim;
        private System.Windows.Forms.CheckBox ckbThanhToanDienTu;
        private System.Windows.Forms.CheckBox chkTienMat;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
    }
}