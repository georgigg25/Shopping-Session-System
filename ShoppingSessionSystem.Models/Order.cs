using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public User Owner { get; set; }
        public List<Product> Products { get; set; }
        public int SessionId { get; set; }

    }
}
