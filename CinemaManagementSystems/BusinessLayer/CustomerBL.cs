using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;
using DataLayer;

namespace BusinessLayer
{
    public class CustomerBL
    {
        private CustomerDL customerDL;
        public CustomerBL()
        {
            customerDL = new CustomerDL ();
        }
        public List<Customers> GetCustomers()
        {
            try
            {
                return (customerDL.GetCustomers());
            }
            catch (SqlException ex)
            {
                throw ex;
            }

        }
        public int Add(Customers customers)
        {
            try
            {
                return customerDL.Add(customers);
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

    }
}
