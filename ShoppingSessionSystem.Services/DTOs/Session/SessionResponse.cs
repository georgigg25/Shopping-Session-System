using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Session
{
    public class SessionResponse
    {
        public bool Success { get; set; }
        public int? SessionId { get; set; }
        public string? ErrorMessage { get; set; }
    }

}
