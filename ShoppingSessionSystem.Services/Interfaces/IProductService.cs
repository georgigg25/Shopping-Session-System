using ShoppingSessionSystem.Services.DTOs.Order;
using ShoppingSessionSystem.Services.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductInfo>> GetShopProductsAsync(int shopId);
        Task<OrderResponse> UpdateProductStockAsync(UpdateProductStockRequest request);
    }


}
