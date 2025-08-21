using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Session
{
    public class SessionOrdersResponse
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public List<SessionOrderDto> Orders { get; set; } = new List<SessionOrderDto>();
    }

    public class SessionOrderDto
    {
        public int OrderId { get; set; }
        public string UserName { get; set; }
        public double OrderTotal { get; set; }
    }

}
