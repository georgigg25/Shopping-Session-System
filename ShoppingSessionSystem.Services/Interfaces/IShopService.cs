using ShoppingSessionSystem.Services.DTOs.Shop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Interfaces
{
    public interface IShopService
    {
        Task<List<ShopInfo>> GetAvailableShopsAsync();
        Task<ShopInfo> GetShopDetailsAsync(int shopId);
    }

}
