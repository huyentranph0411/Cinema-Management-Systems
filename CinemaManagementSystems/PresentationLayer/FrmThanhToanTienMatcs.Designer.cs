namespace PresentationLayer
{
    partial class FrmThanhToanTienMatcs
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
            this.txtTienKhachDua = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbTienThua = new System.Windows.Forms.Label();
            this.lbTongTien = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btThanhToan = new System.Windows.Forms.Button();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.btQuayVe = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtTienKhachDua
            // 
            this.txtTienKhachDua.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.txtTienKhachDua.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTienKhachDua.DefaultText = "";
            this.txtTienKhachDua.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTienKhachDua.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTienKhachDua.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTienKhachDua.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTienKhachDua.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTienKhachDua.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTienKhachDua.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTienKhachDua.Location = new System.Drawing.Point(158, 156);
            this.txtTienKhachDua.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTienKhachDua.Name = "txtTienKhachDua";
            this.txtTienKhachDua.PlaceholderText = "Số tiền khách đưa";
            this.txtTienKhachDua.SelectedText = "";
            this.txtTienKhachDua.Size = new System.Drawing.Size(188, 32);
            this.txtTienKhachDua.TabIndex = 32;
            this.txtTienKhachDua.TextChanged += new System.EventHandler(this.txtTienKhachDua_TextChanged);
            this.txtTienKhachDua.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTienKhachDua_KeyDown);
            // 
            // lbTienThua
            // 
            this.lbTienThua.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbTienThua.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTienThua.Location = new System.Drawing.Point(158, 232);
            this.lbTienThua.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTienThua.Name = "lbTienThua";
            this.lbTienThua.Size = new System.Drawing.Size(188, 23);
            this.lbTienThua.TabIndex = 30;
            this.lbTienThua.Text = "0";
            // 
            // lbTongTien
            // 
            this.lbTongTien.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbTongTien.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTongTien.Location = new System.Drawing.Point(158, 96);
            this.lbTongTien.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTongTien.Name = "lbTongTien";
            this.lbTongTien.Size = new System.Drawing.Size(188, 23);
            this.lbTongTien.TabIndex = 29;
            this.lbTongTien.Text = "0";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(15, 234);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(90, 22);
            this.label22.TabIndex = 28;
            this.label22.Text = "Tiền thừa:";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(15, 166);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(136, 22);
            this.label20.TabIndex = 27;
            this.label20.Text = "Tiền khách đưa:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(15, 98);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(90, 22);
            this.label18.TabIndex = 31;
            this.label18.Text = "Tổng tiền:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGreen;
            this.label1.Location = new System.Drawing.Point(48, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 23);
            this.label1.TabIndex = 33;
            this.label1.Text = "THANH TOÁN TIỀN MẶT";
            // 
            // btThanhToan
            // 
            this.btThanhToan.BackColor = System.Drawing.Color.DarkGreen;
            this.btThanhToan.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThanhToan.ForeColor = System.Drawing.Color.White;
            this.btThanhToan.Location = new System.Drawing.Point(52, 309);
            this.btThanhToan.Name = "btThanhToan";
            this.btThanhToan.Size = new System.Drawing.Size(253, 43);
            this.btThanhToan.TabIndex = 34;
            this.btThanhToan.Text = "Thanh toán";
            this.btThanhToan.UseVisualStyleBackColor = false;
            this.btThanhToan.Click += new System.EventHandler(this.btThanhToan_Click);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.BackColor = System.Drawing.SystemColors.ControlDark;
            this.lblTrangThai.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTrangThai.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrangThai.Location = new System.Drawing.Point(0, 450);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(359, 27);
            this.lblTrangThai.TabIndex = 35;
            this.lblTrangThai.Text = "Trạng thái: ";
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btQuayVe
            // 
            this.btQuayVe.BackColor = System.Drawing.Color.DarkGreen;
            this.btQuayVe.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btQuayVe.ForeColor = System.Drawing.Color.White;
            this.btQuayVe.Location = new System.Drawing.Point(52, 373);
            this.btQuayVe.Name = "btQuayVe";
            this.btQuayVe.Size = new System.Drawing.Size(253, 43);
            this.btQuayVe.TabIndex = 36;
            this.btQuayVe.Text = "Quay về";
            this.btQuayVe.UseVisualStyleBackColor = false;
            this.btQuayVe.Click += new System.EventHandler(this.btQuayVe_Click);
            // 
            // FrmThanhToanTienMatcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(359, 477);
            this.Controls.Add(this.btQuayVe);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.btThanhToan);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTienKhachDua);
            this.Controls.Add(this.lbTienThua);
            this.Controls.Add(this.lbTongTien);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label18);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmThanhToanTienMatcs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmThanhToanTienMatcs";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtTienKhachDua;
        private System.Windows.Forms.Label lbTienThua;
        private System.Windows.Forms.Label lbTongTien;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btThanhToan;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Button btQuayVe;
    }
}