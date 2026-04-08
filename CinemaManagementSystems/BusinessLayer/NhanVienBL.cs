using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;
using TransferObject;
namespace BusinessLayer
{
    public class NhanVienBL
    {
        private NhanVienDL nhanVienDL;
        public NhanVienBL() 
        {
            nhanVienDL = new NhanVienDL();
        }
        public List<NhanVien> GetNhanViens()
        {
            try
            {
                return (nhanVienDL.GetNhanViens());
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }
        public bool KiemTraTonTai(string username)
        {
            return nhanVienDL.KiemTraTonTai(username);
        }
        public int ThemNV(NhanVien nhanvien)
        {
            return nhanVienDL.ThemNV(nhanvien);
        }
        public void XoaNV(int id)
        {
            nhanVienDL.XoaNV(id);
        }

        public void SuaNV(NhanVien nv)
        {
            nhanVienDL.SuaNV(nv);
        }
        public string LayTongNhanVien()
        {
            decimal tong = nhanVienDL.displayNhanVien();
            return tong.ToString();
        }
    }
}
