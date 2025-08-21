using ShoppingSessionSystem.Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Interfaces.Shop
{
    public interface IShopRepository : IBaseRepository<Models.Shop, ShopFilter, ShopUpdate>
    {
        Task<bool> HasActiveSession(int shopId);
    }

}
