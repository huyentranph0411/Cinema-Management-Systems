using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;
using System.Data;
using System.Data.SqlClient;
namespace DataLayer
{
    public class LoginDL: DataProvider
    {
        private DataProvider provider = new DataProvider();
        public bool Login(Account acc)
        {
            string sql="SELECT COUNT (Username) From Users Where UserName='"+acc.Username+"'AND Password= '"+acc.Password+"'";
            try
            {
                return ((int)MyExecuteScalar(sql, CommandType.Text)>0);
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }
        public Account CheckLogin(Account acc)
        {
            string sql = "SELECT Role FROM Users WHERE Username = @username AND Password = @password";
            SqlCommand cmd = new SqlCommand(sql);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@username", acc.Username);
            cmd.Parameters.AddWithValue("@password", acc.Password);

            provider.Connect();
            cmd.Connection = provider.GetConnection(); 
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string role = reader["Role"].ToString();
                provider.DisConnect();
                return new Account(acc.Username, acc.Password, role);
            }

            provider.DisConnect();
            return null;
        }
        public bool checkUsername(string username)
        {
            string sql = $"SELECT COUNT(*) FROM Users WHERE UserName = N'{username}'";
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
        public int Register(Account acc)
        {
            string sql = $"INSERT INTO Users (UserName, Password, Role, SignUpDate) VALUES (N'{acc.Username}', N'{acc.Password}', N'{acc.Role}', N'{acc.SignUpDate}')";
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
