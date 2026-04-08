using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;

namespace PresentationLayer
{
    public partial class FrmMail : Form
    {
        public FrmMail(string emailNguoiNhan)
        {
            InitializeComponent();
            txtNguoiNhan.Text = emailNguoiNhan;
        }
        //thpexzksjzfydpmr
        private void btGui_Click(object sender, EventArgs e)
        {
            string from, to, pass, content;
            from=txtNguoiGui.Text.Trim();
            to=txtNguoiNhan.Text.Trim();
            pass = txtPass.Text.Trim();
            content = txtNoiDung.Text;
            MailMessage mail=new MailMessage();
            mail.To.Add(to);
            mail.From=new MailAddress(from);
            mail.Subject = "HAPPIE CINEMA";
            mail.Body = txtNoiDung.Text;
            SmtpClient smtp= new SmtpClient("smtp.gmail.com");
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.DeliveryMethod= SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(from,pass);
            try
            {
                smtp.Send(mail);
                MessageBox.Show("Gửi mail thành công","Email",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.Close();
            
        }

        private void FrmMail_Load(object sender, EventArgs e)
        {

        }
    }
}
