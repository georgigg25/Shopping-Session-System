using ShoppingSessionSystem.Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Interfaces.Product
{
    public interface IProductRepository : IBaseRepository<Models.Product, ProductFilter, ProductUpdate>
    {
        Task<List<Models.Product>> GetAvailableProducts(int shopId);
        Task UpdateStock(int productId, int quantityChange);
    }
}
