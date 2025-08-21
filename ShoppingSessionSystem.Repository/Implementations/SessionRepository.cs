using OfficeResources.Repository;
using ShoppingSessionSystem.Models;
using ShoppingSessionSystem.Repository.Base;
using ShoppingSessionSystem.Repository.Interfaces.Session;
using ShoppingSessionSystem.Repository.Interfaces.Shop;
using ShoppingSessionSystem.Repository.Interfaces.User;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Implementations
{
    public class SessionRepository : BaseRepository<ShoppingSession, SessionFilter, SessionUpdate>, ISessionRepository
    {
        private readonly IUserRepository _userRepository;
        private readonly IShopRepository _shopRepository;

        public SessionRepository(IUserRepository userRepository, IShopRepository shopRepository)
        {
            _userRepository = userRepository;
            _shopRepository = shopRepository;
        }

        protected override string GetTableName() => "ShoppingSessions";

        protected override string[] GetColumns() => new[]
        {
        "SessionId", "OwnerId", "ShopId", "Deadline",
        "MinimumPrice", "Status"
    };

        protected override ShoppingSession MapEntity(SqlDataReader reader)
        {
            return new ShoppingSession
            {
                SessionId = reader.GetInt32(0),
                Owner = _userRepository.RetrieveAsync(reader.GetInt32(1)).Result,
                CurrentShop = _shopRepository.RetrieveAsync(reader.GetInt32(2)).Result,
                Deadline = reader.GetDateTime(3),
                MinimumPrice = reader.GetDouble(4),
                Status = reader.GetString(5)
            };
        }

        public async Task<List<ShoppingSession>> GetActiveSessions()
        {
            var filter = new SessionFilter
            {
                Status = "Active",
                Deadline = DateTime.Now
            };
            return await RetrieveCollectionAsync(filter).ToListAsync();
        }

        public async Task<double> CalculateSessionTotal(int sessionId)
        {
            using SqlConnection connection = await ConnectionFactory.CreateConnectionAsync();
            using SqlCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT SUM(op.Price * op.Quantity)
                              FROM OrderProducts op
                              JOIN Orders o ON op.OrderId = o.OrderId
                              WHERE o.SessionId = @sessionId";
            command.Parameters.AddWithValue("@sessionId", sessionId);

            var result = await command.ExecuteScalarAsync();
            return result == DBNull.Value ? 0 : Convert.ToDouble(result);
        }

        public Task<bool> CloseSession(int sessionId)
        {
            throw new NotImplementedException();
        }
    }
}
