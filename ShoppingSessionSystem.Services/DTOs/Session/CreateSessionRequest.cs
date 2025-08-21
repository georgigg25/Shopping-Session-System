using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Session
{
    public class CreateSessionRequest
    {
        public int OwnerId { get; set; }
        public int ShopId { get; set; }
        public DateTime Deadline { get; set; }
        public double MinimumPrice { get; set; }
    }
}
