using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DataLayer.CustomerDL;
using TransferObject;
using System.Data;

namespace DataLayer
{
    public class CustomerDL: DataProvider
    {
        public List<Customers> GetCustomers()
            {
                List<Customers> cutomers = new List<Customers>();
                string sql = "SELECT * FROM Customers";
                
                string id, name, phone,email;
                try
                {
                    Connect();
                    SqlDataReader reader = MyExecuteReader(sql, CommandType.Text);
                    while (reader.Read())
                    {
                        id = reader[0].ToString();
                        name = reader[1].ToString();
                        phone = reader[2].ToString();
                        email = reader[3].ToString();
                        Customers customer = new Customers(id,name, phone, email);
                        cutomers.Add(customer);
                    }
                    reader.Close();
                    return cutomers;
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    DisConnect();
                }

            }
        public bool KiemTraTonTai(string customerID)
        {
            string sql = $"SELECT COUNT(*) FROM Customers WHERE CustomerID = N'{customerID}'";
            try
            {
                object result = MyExecuteScalar(sql, CommandType.Text);
                return Convert.ToInt32(result) > 0;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }
        public int Add(Customers customer)
        {
            string sql = " INSERT INTO Customers VALUES(N'"+customer.CustomerId+"',N'" + customer.CustomerName + "', N'" + customer.CustomerPhone + "', N'" + customer.CustomerEmail + "')";
            try
            {
                return (MyExecuteNonQuery(sql, CommandType.Text));
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

    }
 }
