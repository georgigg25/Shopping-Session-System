using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Models
{
    public class ShoppingSession
    {
        public int SessionId { get; set; }
        public List<Order> Orders { get; set; }
        public User Owner { get; set; }
        public Shop CurrentShop { get; set; }
        public DateTime Deadline { get; set; }
        public double MinimumPrice { get; set; }
        public string Status { get; set; }


    }
}
