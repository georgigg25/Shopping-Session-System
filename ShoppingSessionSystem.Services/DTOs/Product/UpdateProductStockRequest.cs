using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.DTOs.Product
{
    public class UpdateProductStockRequest
    {
        public int ProductId { get; set; }
        public int QuantityChange { get; set; }
    }

}
