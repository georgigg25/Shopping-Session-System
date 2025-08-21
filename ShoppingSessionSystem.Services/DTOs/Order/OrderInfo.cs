using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Order
{
    public class OrderInfo
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int SessionId { get; set; }
        public string SessionStatus { get; set; }
        public List<OrderProductInfo> Products { get; set; }
        public double OrderTotal { get; set; }
    }




}
