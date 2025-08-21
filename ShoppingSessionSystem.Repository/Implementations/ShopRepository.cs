using OfficeResources.Repository;
using ShoppingSessionSystem.Models;
using ShoppingSessionSystem.Repository.Base;
using ShoppingSessionSystem.Repository.Interfaces.Shop;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Implementations
{
    public class ShopRepository : BaseRepository<Shop, ShopFilter, ShopUpdate>, IShopRepository
    {
        protected override string GetTableName() => "Shops";

        protected override string[] GetColumns() => new[]
        {
        "ShopId", "ShopName"
    };

        protected override Shop MapEntity(SqlDataReader reader)
        {
            return new Shop
            {
                ShopId = reader.GetInt32(0),
                ShopName = reader.GetString(1)
            };
        }

        public async Task<bool> HasActiveSession(int shopId)
        {
            using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
            using SqlCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT COUNT(*) FROM ShoppingSessions 
                              WHERE ShopId = @shopId AND Status = 'Active' 
                              AND Deadline > GETDATE()";
            command.Parameters.AddWithValue("@shopId", shopId);

            int count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }
    }
}
