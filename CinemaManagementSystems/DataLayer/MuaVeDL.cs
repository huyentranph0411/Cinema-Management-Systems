using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using TransferObject;
using System.Windows.Forms;

namespace DataLayer
{
    public class MuaVeDL : DataProvider
    {
        // Lấy danh sách ghế đã đặt theo MovieID
        public List<int> LayGheDaDat(string movieID)
        {
            if (string.IsNullOrEmpty(movieID))
                throw new ArgumentException("Mã phim không được để trống hoặc null.", nameof(movieID));

            List<int> gheDaDat = new List<int>();
            string sql = "SELECT SeatID FROM BuyTickets WHERE MovieID = @movieID";

            try
            {
                Connect();
                using (SqlCommand cmd = new SqlCommand(sql, GetConnection()))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@movieID", movieID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            gheDaDat.Add(Convert.ToInt32(reader["SeatID"]));
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách ghế đã đặt cho MovieID '{movieID}': {ex.Message}", ex);
            }
            finally
            {
                DisConnect();
            }

            return gheDaDat;
        }

        public int ThemVe(MuaVe ve)
        {
            if (ve == null || string.IsNullOrEmpty(ve.MovieID) || string.IsNullOrEmpty(ve.SeatID))
                throw new ArgumentException("Thông tin vé không hợp lệ.", nameof(ve));

            string sql = "INSERT INTO BuyTickets (MovieID, SeatID, Price, GuestMoney, ChangeMoney, Status, Date, CustomerName, CustomerPhone, CustomerEmail, PaymentMethod,PaymentName, MovieName) " +
                         "VALUES (@movieID, @seatID, @price, @guestMoney, @changeMoney, @status, @date, @customerName,@customerPhone,@customerEmail,@paymentMethod,@paymentName, @moviename)";

            try
            {
                Connect();
                using (SqlCommand cmd = new SqlCommand(sql, GetConnection()))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@movieID", ve.MovieID);
                    cmd.Parameters.AddWithValue("@seatID", ve.SeatID);
                    cmd.Parameters.AddWithValue("@price", ve.Price);
                    cmd.Parameters.AddWithValue("@guestMoney", ve.GuestMoney);
                    cmd.Parameters.AddWithValue("@changeMoney", ve.ChangeMoney);
                    cmd.Parameters.AddWithValue("@status", "Đã thanh toán");
                    cmd.Parameters.AddWithValue("@date", ve.Date);
                    cmd.Parameters.AddWithValue("@customerName", ve.CustomerName);
                    cmd.Parameters.AddWithValue("@customerPhone", ve.CustomerPhone);
                    cmd.Parameters.AddWithValue("@customerEmail", ve.CustomerEmail);
                    cmd.Parameters.AddWithValue("@paymentMethod", ve.PaymentMethod);
                    cmd.Parameters.AddWithValue("@paymentName", ve.PaymentName);
                    cmd.Parameters.AddWithValue("@moviename", ve.MovieName);
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Lỗi khi lưu thông tin vé cho MovieID '{ve.MovieID}': {ex.Message}", ex);
            }
            finally
            {
                DisConnect();
            }
        }
        public decimal displayTongTien()
        {
            string selectData = "select SUM(Price) as TongTien from BuyTickets WHERE Status='Đã thanh toán'";
            DataProvider provider = new DataProvider();
            object result = provider.MyExecuteScalar(selectData, CommandType.Text);
            return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }
        public DataTable getAllBuyTickets()
        {
            string sql = "Select * from BuyTickets";
            return ExecuteQuery(sql);
        }
        public List<MuaVe> LayTatCaVe()
        {
            DataTable dt = getAllBuyTickets(); // Hàm đã có sẵn
            List<MuaVe> danhSachVe = new List<MuaVe>();

            foreach (DataRow row in dt.Rows)
            {
                MuaVe ve = new MuaVe
                {
                    MovieID = row["MovieID"].ToString(),
                    SeatID = row["SeatID"].ToString(),
                    Price = float.Parse(row["Price"].ToString()),
                    GuestMoney = float.Parse(row["GuesMoney"].ToString()),
                    ChangeMoney = float.Parse(row["ChangeMoney"].ToString()),
                    Status= row["Status"].ToString(),
                    Date = DateTime.Now,
                    CustomerName = row["CustomerName"].ToString(),
                    CustomerPhone = row["CustomerPhone"].ToString(),
                    CustomerEmail = row["CustomerEmail"].ToString(),
                    PaymentMethod = row["PaymentMethod"].ToString(),
                    PaymentName = row["PaymentName"].ToString(),

                };
                danhSachVe.Add(ve);
            }

            return danhSachVe;
        }

    }
}

 


