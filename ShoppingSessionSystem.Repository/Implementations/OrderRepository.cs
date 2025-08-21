using OfficeResources.Repository;
using ShoppingSessionSystem.Models;
using ShoppingSessionSystem.Repository.Base;
using ShoppingSessionSystem.Repository.Interfaces.Order;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Implementations
{
    public class OrderRepository : BaseRepository<Order, OrderFilter, OrderUpdate>, IOrderRepository
    {
        protected override string GetTableName() => "Orders";

        protected override string[] GetColumns() => new[]
        {
        "OrderId", "OwnerId", "SessionId"
    };

        protected override Order MapEntity(SqlDataReader reader)
        {
            return new Order
            {
                OrderId = reader.GetInt32(0),
                Owner = new User { UserId = reader.GetInt32(1) },
            };
        }

        public async Task<bool> UserHasActiveOrder(int userId, int sessionId)
        {
            using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
            using SqlCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT COUNT(*) FROM Orders 
                              WHERE OwnerId = @userId AND SessionId = @sessionId";
            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@sessionId", sessionId);

            int count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }

        public async Task AddProductsToOrder(int orderId, List<Product> products)
        {
            using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                foreach (var product in products)
                {
                    using SqlCommand command = connection.CreateCommand();
                    command.Transaction = transaction;
                    command.CommandText = @"INSERT INTO OrderProducts 
                                      (OrderId, ProductId, Quantity, Price) 
                                      VALUES (@orderId, @productId, @quantity, @price)";

                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@productId", product.ProductId);
                    command.Parameters.AddWithValue("@quantity", product.Quantity);
                    command.Parameters.AddWithValue("@price", product.Price);

                    await command.ExecuteNonQueryAsync();
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public Task<Order> GetUserOrderForSession(int userId, int sessionId)
        {
            throw new NotImplementedException();
        }

        public Task AddProductToOrder(int orderId, int productId, int quantity)
        {
            throw new NotImplementedException();
        }

        public Task RemoveProductFromOrder(int orderId, int productId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductQuantity(int orderId, int productId, int newQuantity)
        {
            throw new NotImplementedException();
        }

        public Task AddProductToOrderAsync(int orderId, int productId, int quantity)
        {
            throw new NotImplementedException();
        }
    }
}
