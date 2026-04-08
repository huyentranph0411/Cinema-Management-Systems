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
using DataLayer;
using System.Data.SqlClient;
using System.Xml.Linq;
using System.Web.UI.Design.WebControls;
namespace PresentationLayer
{
    public partial class FrmCustomers : Form
    {
        private CustomerBL customerBL;
        public FrmCustomers()
        {
            InitializeComponent();
            customerBL = new CustomerBL();
            LoadCustomer();
        }
        private void LoadCustomer()
        {
            try
            {
                List<Customers> customers = customerBL.GetCustomers();
                dgvDanhSachKhachHang.DataSource = customers;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public bool isEmpty()
        {
            return txtHoTen.Text == "" || txtSDT.Text == "" || txtEmail.Text == "";
        }
        private void btThem_Click(object sender, EventArgs e)
        {
            string id, name, phone, email;
            id = txtID.Text;
            name = txtHoTen.Text;
            phone = txtSDT.Text.Trim();
            email = txtEmail.Text.Trim();

            Customers customer = new Customers(id,name, phone, email);
            try
            {
                int numberOfRows = customerBL.Add(customer);
                if (numberOfRows > 0)
                {
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadCustomer();
        }

        private void FrmCustomers_Load(object sender, EventArgs e)
        {
        }

        private void dgvDanhSachKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvDanhSachKhachHang.Rows[e.RowIndex];
                txtID.Text=row.Cells[0].Value.ToString();
                txtHoTen.Text = row.Cells[1].Value.ToString();
                txtSDT.Text = row.Cells[2].Value.ToString();
                txtEmail.Text = row.Cells[3].Value.ToString();
            }
        }
        DataProvider data=new DataProvider(); 
       

        }
    }

