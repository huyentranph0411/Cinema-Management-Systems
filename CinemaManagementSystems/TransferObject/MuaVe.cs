using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferObject
{
    public class MuaVe
    {
      
        public MuaVe() { }

        public MuaVe(string iD, string movieID, string title, string customerName, string customerPhone, string customerEmail, string address, string seatID, float price, float guestMoney, float changeMoney, string status, string paymentMethod, string paymentName, DateTime date, string movieName)
        {
            ID = iD;
            MovieID = movieID;
            Title = title;
            CustomerName = customerName;
            CustomerPhone = customerPhone;
            CustomerEmail = customerEmail;
            Address = address;
            SeatID = seatID;
            Price = price;
            GuestMoney = guestMoney;
            ChangeMoney = changeMoney;
            Status = status;
            PaymentMethod = paymentMethod;
            PaymentName = paymentName;
            Date = date;
            MovieName = movieName;
        }

        public string ID { get; set; }
        public string MovieID { get; set; }
        public string Title { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string Address { get; set; }
        public string SeatID { get; set; }
        public float Price { get; set; }
        public float GuestMoney { get; set; }
        public float ChangeMoney { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentName { get; set; }
        public DateTime Date { get; set; }
        public string MovieName { get; set; }

    }
    

}
