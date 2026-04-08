using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;

namespace DataLayer
{
    public class NhanVienDL:DataProvider
    {
        public List<NhanVien> GetNhanViens()
        {
            List<NhanVien> nhanviens = new List<NhanVien>();
            string sql = "SELECT * FROM Users";
            int userID;
            string userName, password, role, signUpDate;
            try
            {
                Connect();
                SqlDataReader reader = MyExecuteReader(sql, CommandType.Text);
                while (reader.Read())
                {
                    userID = (int)reader[0];
                    userName = reader[1].ToString();
                    password = reader[2].ToString();
                    role = reader[3].ToString();
                    signUpDate = reader[4].ToString();
                    NhanVien nhanvien = new NhanVien(userID, userName, password, role, signUpDate);
                    nhanviens.Add(nhanvien);
                }
                reader.Close();
                return nhanviens;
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
        public int ThemNV(NhanVien nhanvien)
        {
            string sql = "INSERT INTO Users VALUES(N'"+nhanvien.UserName+"',N'"+nhanvien.Password+"',N'"+nhanvien.Role+"',N'"+nhanvien.SignUpDate+"')";
            try
            {
                return (MyExecuteNonQuery(sql,CommandType.Text));
            }
            catch(SqlException ex) 
            {
                throw ex;
            }

        }
        public bool KiemTraTonTai(string username)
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
        public void XoaNV(int id)
        {
            string sql = $"DELETE FROM Users WHERE UserID = {id}";
            MyExecuteNonQuery(sql, CommandType.Text);
        }

        public void SuaNV(NhanVien nv)
        {
            string sql = $"UPDATE Users SET UserName = N'{nv.UserName}', Password = N'{nv.Password}', Role = N'{nv.Role}', SignUpDate = N'{nv.SignUpDate}' WHERE UserID = {nv.UserID}";
            MyExecuteNonQuery(sql, CommandType.Text);
        }
        public decimal displayNhanVien()
        {
            string selectData = "select COUNT(UserID) as TongNhanVien from Users WHERE Role='staff'";
            DataProvider provider = new DataProvider();
            object result=provider.MyExecuteScalar(selectData, CommandType.Text);
            return result !=DBNull.Value ? Convert.ToDecimal(result) : 0;
        }
    }
}
