using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Interfaces.Session
{
    public class SessionFilter
    {
        public int? SessionId { get; set; }
        public int? ShopId { get; set; }
        public string? Status { get; set; }
        public DateTime? Deadline { get; set; }

        public bool? ActiveOnly { get; set; }
    }

}
