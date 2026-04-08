namespace PresentationLayer
{
    partial class ViDienTu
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViDienTu));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbVi = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.btThanhToan = new System.Windows.Forms.Button();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.imageListThanhToan = new System.Windows.Forms.ImageList(this.components);
            this.btQuayVe = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGreen;
            this.label1.Location = new System.Drawing.Point(50, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(257, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "THANH TOÁN VÍ ĐIỆN TỬ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(50, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Chọn ví:";
            // 
            // cbbVi
            // 
            this.cbbVi.FormattingEnabled = true;
            this.cbbVi.ItemHeight = 16;
            this.cbbVi.Items.AddRange(new object[] {
            "ZaloPay",
            "Momo",
            "VNPAY"});
            this.cbbVi.Location = new System.Drawing.Point(150, 65);
            this.cbbVi.Name = "cbbVi";
            this.cbbVi.Size = new System.Drawing.Size(157, 24);
            this.cbbVi.TabIndex = 2;
            this.cbbVi.SelectedIndexChanged += new System.EventHandler(this.cbbVi_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(50, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Tổng tiền:";
            // 
            // txtTongTien
            // 
            this.txtTongTien.Location = new System.Drawing.Point(152, 120);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.Size = new System.Drawing.Size(155, 22);
            this.txtTongTien.TabIndex = 3;
            // 
            // btThanhToan
            // 
            this.btThanhToan.BackColor = System.Drawing.Color.DarkGreen;
            this.btThanhToan.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThanhToan.ForeColor = System.Drawing.Color.White;
            this.btThanhToan.Location = new System.Drawing.Point(54, 168);
            this.btThanhToan.Name = "btThanhToan";
            this.btThanhToan.Size = new System.Drawing.Size(253, 43);
            this.btThanhToan.TabIndex = 4;
            this.btThanhToan.Text = "Thanh toán";
            this.btThanhToan.UseVisualStyleBackColor = false;
            this.btThanhToan.Click += new System.EventHandler(this.btThanhToan_Click);
            // 
            // picLogo
            // 
            this.picLogo.Location = new System.Drawing.Point(85, 276);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(189, 155);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 5;
            this.picLogo.TabStop = false;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.BackColor = System.Drawing.SystemColors.ControlDark;
            this.lblTrangThai.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrangThai.Location = new System.Drawing.Point(-5, 441);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(386, 27);
            this.lblTrangThai.TabIndex = 1;
            this.lblTrangThai.Text = "Trạng thái: ";
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // imageListThanhToan
            // 
            this.imageListThanhToan.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListThanhToan.ImageStream")));
            this.imageListThanhToan.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListThanhToan.Images.SetKeyName(0, "momo.jpg");
            this.imageListThanhToan.Images.SetKeyName(1, "vnpay.jpg");
            this.imageListThanhToan.Images.SetKeyName(2, "zalopay.jpg");
            // 
            // btQuayVe
            // 
            this.btQuayVe.BackColor = System.Drawing.Color.DarkGreen;
            this.btQuayVe.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btQuayVe.ForeColor = System.Drawing.Color.White;
            this.btQuayVe.Location = new System.Drawing.Point(54, 217);
            this.btQuayVe.Name = "btQuayVe";
            this.btQuayVe.Size = new System.Drawing.Size(253, 43);
            this.btQuayVe.TabIndex = 35;
            this.btQuayVe.Text = "Quay về";
            this.btQuayVe.UseVisualStyleBackColor = false;
            this.btQuayVe.Click += new System.EventHandler(this.btQuayVe_Click);
            // 
            // ViDienTu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(359, 477);
            this.Controls.Add(this.btQuayVe);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.btThanhToan);
            this.Controls.Add(this.txtTongTien);
            this.Controls.Add(this.cbbVi);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ViDienTu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ViDienTu";
            this.Load += new System.EventHandler(this.ViDienTu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbVi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.Button btThanhToan;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ImageList imageListThanhToan;
        private System.Windows.Forms.Button btQuayVe;
    }
}