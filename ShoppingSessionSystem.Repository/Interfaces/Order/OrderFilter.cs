using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Interfaces.Order
{
    public class OrderFilter
    {
        public int? OrderId { get; set; }
        public int? SessionId { get; set; }
        public int? UserId { get; set; }
    }
}
