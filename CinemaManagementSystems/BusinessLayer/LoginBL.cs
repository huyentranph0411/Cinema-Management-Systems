using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;
using TransferObject;
using System.Data;
using System.Data.SqlClient;
namespace BusinessLayer
{
    public class LoginBL
    {
        private LoginDL loginDL = new LoginDL();

        public Account Login(Account acc)
        {
            return loginDL.CheckLogin(acc);
        }
        public bool KiemTraTonTai(string username)
        {
            return loginDL.checkUsername(username);
        }

        public bool Register(Account acc)
        {
            return loginDL.Register(acc) > 0;
        }
    }

}
