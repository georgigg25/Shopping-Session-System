using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Interfaces.Product
{
    public class ProductUpdate
    {
        public double? Price { get; set; }
        public int? Quantity { get; set; }
    }
}
