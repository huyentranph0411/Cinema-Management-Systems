using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;
using System.Data.SqlClient;
using System.Data;

namespace DataLayer
{
    public class ThongTinKHDL: DataProvider
    {
        public int ThemKhachHang(Customers cus)
        {
            string sql = $"INSERT INTO Customers (CustomerID, CustomerName, CustomerPhone, CustomerEmail) VALUES (N'{cus.CustomerId}', N'{cus.CustomerName}', N'{cus.CustomerPhone}', N'{cus.CustomerEmail}')";
            try
            {
                return MyExecuteNonQuery(sql, CommandType.Text);
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }
    }
}
