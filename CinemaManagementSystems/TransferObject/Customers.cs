using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferObject
{
    public class Customers
    {
        public Customers(string customerId, string customerName, string customerPhone, string customerEmail)
        {
            CustomerId = customerId;
            CustomerName = customerName;
            CustomerPhone = customerPhone;
            CustomerEmail = customerEmail;
        }

       public string CustomerId { get; set; }
        public string CustomerName  { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        
    }
}
