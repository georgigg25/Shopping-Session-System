using ShoppingSessionSystem.Services.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Shop
{
    public class ShopInfo
    {
        public int ShopId { get; set; }
        public string ShopName { get; set; }
        public bool HasActiveSession { get; set; }
        public List<ProductInfo> AvailableProducts { get; set; }
    }

}
