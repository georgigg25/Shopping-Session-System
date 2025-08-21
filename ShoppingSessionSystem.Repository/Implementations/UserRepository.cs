using ShoppingSessionSystem.Models;
using ShoppingSessionSystem.Repository.Base;
using ShoppingSessionSystem.Repository.Interfaces.User;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Implementations
{
    public class UserRepository : BaseRepository<User, UserFilter, UserUpdate>, IUserRepository
    {
        protected override string GetTableName() => "Users";

        protected override string[] GetColumns() => new[]
        {
        "UserId", "Name", "Email", "Department", "Phone"
    };

        protected override User MapEntity(SqlDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Email = reader.GetString(2),
                Department = reader.GetString(3),
                Phone = reader.GetString(4)
            };
        }

        public Task<bool> IsUserInDepartment(int userId, string department)
        {
            throw new NotImplementedException();
        }
    }
}
