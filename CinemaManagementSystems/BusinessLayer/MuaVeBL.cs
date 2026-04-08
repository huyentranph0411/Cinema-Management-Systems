using DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TransferObject;

namespace BusinessLayer
{
    public class MuaVeBL
    {
        private MuaVeDL muaveDL = new MuaVeDL();


        // Lấy danh sách ghế trống theo MovieID
        public List<int> LayDanhSachGheDaMua(string movieID)
        {
            return muaveDL.LayGheDaDat(movieID);
        }
        // Tính tổng tiền
        public decimal TinhTongTien( decimal tongGiaVe, int soBap, int soNuoc, int loaiBap, int loaiNuoc)
        {
            decimal giaBap;
            switch (loaiBap)
            {                               
                case 0:
                case 1:
                    giaBap = 60;
                    break;
                case 2:
                    giaBap = 50;
                    break;
                default:
                    giaBap = 0;
                    break;
            }
            decimal giaNuoc = loaiNuoc >= 0 ? 50 : 0;

            return(tongGiaVe) + (giaBap * soBap) + (giaNuoc * soNuoc);
        }

        // Lưu thông tin vé
        public bool ThemVe(MuaVe muaVe)
        {
            if (muaVe == null || string.IsNullOrEmpty(muaVe.MovieID) || string.IsNullOrEmpty(muaVe.SeatID))
                throw new ArgumentException("Thông tin vé không hợp lệ.");

            int rowsAffected = muaveDL.ThemVe(muaVe);
            return rowsAffected > 0;
        }
        public DataTable GetBuyTickets()
        {
            return muaveDL.getAllBuyTickets();
        }
        public List<MuaVe> LayDanhSachVeTheoPhim(string tenPhim)
        {
            List<MuaVe> danhSachVe = muaveDL.LayTatCaVe();  // Gọi lấy tất cả vé trước
            return danhSachVe.Where(v => v.MovieName == tenPhim).ToList(); // Lọc theo tên phim
        }


        public string LayTongTien()
        {
            decimal tongtien = muaveDL.displayTongTien();
            return tongtien.ToString();
        }
        
    }
}

