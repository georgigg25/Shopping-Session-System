using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Session
{
    public class CloseSessionRequest
    {
        public int SessionId { get; set; }
        public int RequestedByUserId { get; set; }
    }

}
