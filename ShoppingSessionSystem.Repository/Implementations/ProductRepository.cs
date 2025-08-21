using ShoppingSessionSystem.Models;
using ShoppingSessionSystem.Repository.Base;
using ShoppingSessionSystem.Repository.Interfaces.Product;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Implementations
{
    public class ProductRepository : BaseRepository<Product, ProductFilter, ProductUpdate>, IProductRepository
    {
        protected override string GetTableName() => "Products";

        protected override string[] GetColumns() => new[]
        {
        "ProductId", "ProductName", "Quantity", "Price"
    };

        protected override Product MapEntity(SqlDataReader reader)
        {
            return new Product
            {
                ProductId = reader.GetInt32(0),
                ProductName = reader.GetString(1),
                Quantity = reader.GetInt32(2),
                Price = reader.GetDouble(3),
            };
        }

        public async Task<List<Product>> GetShopProducts(int shopId)
        {
            var filter = new ProductFilter { ShopId = shopId };
            return await RetrieveCollectionAsync(filter).ToListAsync();
        }

        public Task<List<Product>> GetAvailableProducts(int shopId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateStock(int productId, int quantityChange)
        {
            throw new NotImplementedException();
        }
    }
}
