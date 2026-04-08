using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferObject
{
    public class NhanVien
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string SignUpDate { get; set; }
        public NhanVien(int userID, string userName, string password, string role, string signUpDate)
        {
            UserID = userID;
            UserName = userName;
            Password = password;
            Role = role;
            SignUpDate = signUpDate;
        }
    }
}
