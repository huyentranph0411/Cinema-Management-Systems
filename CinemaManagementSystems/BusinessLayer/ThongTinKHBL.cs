using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferObject;
using DataLayer;

namespace BusinessLayer
{
    public class ThongTinKHBL
    {
        private ThongTinKHDL thongTinKHDL = new ThongTinKHDL();
        public bool ThemKhachHang(Customers cus)
        {
            return thongTinKHDL.ThemKhachHang(cus) > 0;
        }
    }
}
