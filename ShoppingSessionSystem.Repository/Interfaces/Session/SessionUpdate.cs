using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Interfaces.Session
{
    public class SessionUpdate
    {
        public DateTime? Deadline { get; set; }
        public string? Status { get; set; }
    }
}
