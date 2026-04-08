namespace PresentationLayer
{
    partial class FrmMuaVe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMuaVe));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvPhimDangChieu = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbthoiluong = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btXoa1 = new System.Windows.Forms.Button();
            this.btChonPhim = new System.Windows.Forms.Button();
            this.lbGiaVe = new System.Windows.Forms.Label();
            this.lbTheLoai = new System.Windows.Forms.Label();
            this.lbTenPhim = new System.Windows.Forms.Label();
            this.lbMaPhim = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhimDangChieu)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dgvPhimDangChieu);
            this.panel1.Location = new System.Drawing.Point(13, 15);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1191, 325);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Phim đang chiếu";
            // 
            // dgvPhimDangChieu
            // 
            this.dgvPhimDangChieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhimDangChieu.Location = new System.Drawing.Point(17, 41);
            this.dgvPhimDangChieu.Margin = new System.Windows.Forms.Padding(4);
            this.dgvPhimDangChieu.Name = "dgvPhimDangChieu";
            this.dgvPhimDangChieu.RowHeadersWidth = 51;
            this.dgvPhimDangChieu.Size = new System.Drawing.Size(1154, 268);
            this.dgvPhimDangChieu.TabIndex = 0;
            this.dgvPhimDangChieu.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhimDangChieu_CellContentClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lbthoiluong);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.btXoa1);
            this.panel2.Controls.Add(this.btChonPhim);
            this.panel2.Controls.Add(this.lbGiaVe);
            this.panel2.Controls.Add(this.lbTheLoai);
            this.panel2.Controls.Add(this.lbTenPhim);
            this.panel2.Controls.Add(this.lbMaPhim);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Location = new System.Drawing.Point(13, 348);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1191, 355);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lbthoiluong
            // 
            this.lbthoiluong.AutoSize = true;
            this.lbthoiluong.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbthoiluong.Location = new System.Drawing.Point(1026, 23);
            this.lbthoiluong.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbthoiluong.Name = "lbthoiluong";
            this.lbthoiluong.Size = new System.Drawing.Size(38, 23);
            this.lbthoiluong.TabIndex = 3;
            this.lbthoiluong.Text = "----";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(893, 23);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 23);
            this.label5.TabIndex = 4;
            this.label5.Text = "Thời lượng:";
            // 
            // btXoa1
            // 
            this.btXoa1.BackColor = System.Drawing.Color.DarkGreen;
            this.btXoa1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btXoa1.ForeColor = System.Drawing.Color.White;
            this.btXoa1.Location = new System.Drawing.Point(908, 219);
            this.btXoa1.Margin = new System.Windows.Forms.Padding(4);
            this.btXoa1.Name = "btXoa1";
            this.btXoa1.Size = new System.Drawing.Size(156, 50);
            this.btXoa1.TabIndex = 2;
            this.btXoa1.Text = "Xóa";
            this.btXoa1.UseVisualStyleBackColor = false;
            this.btXoa1.Click += new System.EventHandler(this.button2_Click);
            // 
            // btChonPhim
            // 
            this.btChonPhim.BackColor = System.Drawing.Color.DarkGreen;
            this.btChonPhim.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btChonPhim.ForeColor = System.Drawing.Color.White;
            this.btChonPhim.Location = new System.Drawing.Point(578, 219);
            this.btChonPhim.Margin = new System.Windows.Forms.Padding(4);
            this.btChonPhim.Name = "btChonPhim";
            this.btChonPhim.Size = new System.Drawing.Size(156, 50);
            this.btChonPhim.TabIndex = 2;
            this.btChonPhim.Text = "Chọn phim";
            this.btChonPhim.UseVisualStyleBackColor = false;
            this.btChonPhim.Click += new System.EventHandler(this.button1_Click);
            // 
            // lbGiaVe
            // 
            this.lbGiaVe.AutoSize = true;
            this.lbGiaVe.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGiaVe.Location = new System.Drawing.Point(1026, 88);
            this.lbGiaVe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbGiaVe.Name = "lbGiaVe";
            this.lbGiaVe.Size = new System.Drawing.Size(38, 23);
            this.lbGiaVe.TabIndex = 1;
            this.lbGiaVe.Text = "----";
            // 
            // lbTheLoai
            // 
            this.lbTheLoai.AutoSize = true;
            this.lbTheLoai.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTheLoai.Location = new System.Drawing.Point(696, 144);
            this.lbTheLoai.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTheLoai.Name = "lbTheLoai";
            this.lbTheLoai.Size = new System.Drawing.Size(38, 23);
            this.lbTheLoai.TabIndex = 1;
            this.lbTheLoai.Text = "----";
            // 
            // lbTenPhim
            // 
            this.lbTenPhim.AutoSize = true;
            this.lbTenPhim.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTenPhim.Location = new System.Drawing.Point(696, 83);
            this.lbTenPhim.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTenPhim.Name = "lbTenPhim";
            this.lbTenPhim.Size = new System.Drawing.Size(38, 23);
            this.lbTenPhim.TabIndex = 1;
            this.lbTenPhim.Text = "----";
            // 
            // lbMaPhim
            // 
            this.lbMaPhim.AutoSize = true;
            this.lbMaPhim.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaPhim.Location = new System.Drawing.Point(696, 23);
            this.lbMaPhim.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbMaPhim.Name = "lbMaPhim";
            this.lbMaPhim.Size = new System.Drawing.Size(38, 23);
            this.lbMaPhim.TabIndex = 1;
            this.lbMaPhim.Text = "----";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(893, 83);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 23);
            this.label8.TabIndex = 1;
            this.label8.Text = "Giá vé:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(575, 141);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 23);
            this.label6.TabIndex = 1;
            this.label6.Text = "Thể loại:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(575, 81);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 23);
            this.label4.TabIndex = 1;
            this.label4.Text = "Tên phim:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(575, 21);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 23);
            this.label3.TabIndex = 1;
            this.label3.Text = "Mã phim:";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.pictureBox1);
            this.panel4.Location = new System.Drawing.Point(112, 21);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(220, 247);
            this.panel4.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(220, 247);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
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
            // FrmMuaVe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1217, 719);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmMuaVe";
            this.Text = "FrmMuaVe";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhimDangChieu)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvPhimDangChieu;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btXoa1;
        private System.Windows.Forms.Button btChonPhim;
        private System.Windows.Forms.Label lbGiaVe;
        private System.Windows.Forms.Label lbTheLoai;
        private System.Windows.Forms.Label lbTenPhim;
        private System.Windows.Forms.Label lbMaPhim;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbthoiluong;
        private System.Windows.Forms.Label label5;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
    }
}