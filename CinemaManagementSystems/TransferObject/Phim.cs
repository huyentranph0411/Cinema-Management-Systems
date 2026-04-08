using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferObject
{
    public class Phim
    {
        public string MovieID { get; set; }//0
        public string Title { get; set; }//1
        public string Genre { get; set; }//2
        public int Duration { get; set; } //3
        public string Status { get; set; }//4
        public string Capacity { get; set; }//5
        public decimal Price { get; set; }//6
        public string Picture { get; set; }//7

        public Phim() { }

        public Phim(string movieID, string title, string genre, int duration, string status, string capacity, decimal price, string picture)
        {
            MovieID = movieID;
            Title = title;
            Genre = genre;
            Duration = duration;

            Status = status;
            Capacity = capacity;
            Price = price;
            Picture = picture;
       
        }
      
    }
}