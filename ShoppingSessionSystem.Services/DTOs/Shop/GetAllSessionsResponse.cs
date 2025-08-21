using ShoppingSessionSystem.Services.DTOs.Session;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Shop
{
    public class GetAllSessionsResponse
    {
        public List<SessionInfo> Sessions { get; set; }
        public int TotalCount { get; set; }
    }


}
