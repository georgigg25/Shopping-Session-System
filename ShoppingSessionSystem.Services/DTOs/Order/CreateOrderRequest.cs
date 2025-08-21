using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Order
{
    public class CreateOrderRequest
    {
        public int UserId { get; set; }
        public int SessionId { get; set; }
    }

}
