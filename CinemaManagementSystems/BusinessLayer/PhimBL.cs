using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TransferObject;

namespace BusinessLayer
{
    public class PhimBL
    {
        private PhimDL phimDL;

        public PhimBL()
        {
            phimDL = new PhimDL();
        }

        public List<Phim> LayTatCaPhim()
        {
            return phimDL.LayTatCaPhim();
        }

        public bool DaTonTai(string movieID)
        {
            return phimDL.KiemTraTrungMaPhim(movieID);
        }

        public int ThemPhim(Phim phim)
        {
            return phimDL.ThemPhim(phim);
        }

        public int CapNhatPhim(Phim phim)
        {
            return phimDL.CapNhatPhim(phim);
        }
        public int XoaPhim(string movieID)
        {
            return phimDL.XoaPhim(movieID);
        }
        public string LayTongPhim()
        {
            return phimDL.displayPhimcosan().ToString();
            
        }
        public void displayTongPhimTable()
        {
            phimDL.LayTatCaPhim();
        }
        public string LayTenPhim(string movieID)
        {
            return phimDL.LayTenPhimTheoID(movieID);
        }

    }
}
