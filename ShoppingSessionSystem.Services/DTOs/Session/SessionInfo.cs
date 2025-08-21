using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Session
{
    public class SessionInfo
    {
        public int SessionId { get; set; }
        public int OwnerId { get; set; }
        public string OwnerName { get; set; }
        public int ShopId { get; set; }
        public string ShopName { get; set; }
        public DateTime Deadline { get; set; }
        public double MinimumPrice { get; set; }
        public string Status { get; set; }
        public double CurrentTotal { get; set; }
    }

}
