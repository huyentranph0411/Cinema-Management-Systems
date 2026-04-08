using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using TransferObject;
using System.Windows.Forms;

namespace DataLayer
{
    public class PhimDL : DataProvider
    {
        public List<Phim> LayTatCaPhim()
        {
            List<Phim> dsPhim = new List<Phim>();
            string sql = "SELECT * FROM Movies";
            try
            {
                Connect();
                SqlDataReader reader = MyExecuteReader(sql, CommandType.Text);
                while (reader.Read())
                {
                    Phim phim = new Phim
                    {
                        MovieID = reader["MovieID"].ToString(),
                        Title = reader["Title"].ToString(),
                        Genre = reader["Genre"].ToString(),
                        Duration = Convert.ToInt32(reader["Duration"]),
                        Status = reader["Status"].ToString(),
                        Capacity = reader["Capacity"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Picture= reader["Picture"].ToString()
                    };
                    dsPhim.Add(phim);
                }
                reader.Close();
            }
            finally
            {
                DisConnect();
            }
            return dsPhim;

        }
        public bool KiemTraTrungMaPhim(string movieID)
        {
            string sql = $"SELECT COUNT(*) FROM Movies WHERE MovieID = N'{movieID}'";
            object result = MyExecuteScalar(sql, CommandType.Text);
            return Convert.ToInt32(result) > 0;
        }

        public int ThemPhim(Phim phim)
        {
            string sql = $"INSERT INTO Movies(Title, Genre, Duration, Status, Capacity, Price,Picture) " +
                         $"VALUES(N'{phim.Title}', N'{phim.Genre}', N'{phim.Duration}', N'{phim.Status}', N'{phim.Capacity}', N'{phim.Price}',N'{phim.Picture}')";

            return MyExecuteNonQuery(sql, CommandType.Text);
        }

        public int XoaPhim(string iD)
        {
            string sql = $"DELETE FROM Movies WHERE MovieID = N'{iD}'";
            return MyExecuteNonQuery(sql, CommandType.Text);
        }

        public int CapNhatPhim(Phim phim)
        {
            string sql = $"UPDATE Movies SET " +
                         $"Title = N'{phim.Title}', Genre = N'{phim.Genre}', Duration = {phim.Duration}, " +
                         $"Status = N'{phim.Status}', " +
                         $"Capacity = N'{phim.Capacity}', Price = {phim.Price} " +
                         $"WHERE MovieID = N'{phim.MovieID}'";
            return MyExecuteNonQuery(sql, CommandType.Text);
        }
        public decimal displayPhimcosan()
        {
            string selectData = "select COUNT(Title) as TongPhimDangCo from Movies WHERE Status=N'Có sẵn'";
            DataProvider provider = new DataProvider();
            object result = provider.MyExecuteScalar(selectData, CommandType.Text);
            return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }
        public string LayTenPhimTheoID(string movieID)
        {
            string query = "SELECT Title FROM Movies WHERE MovieID = @MovieID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MovieID", movieID)
            };

            DataTable dt = ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["Title"].ToString();
            }

            return string.Empty;
        }

    }
}
    