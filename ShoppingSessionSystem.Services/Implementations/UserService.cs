using ShoppingSessionSystem.Repository.Interfaces.User;
using ShoppingSessionSystem.Services.DTOs.User;
using ShoppingSessionSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserInfo> GetUserDetailsAsync(int userId)
        {
            var user = await _userRepository.RetrieveAsync(userId);
            return new UserInfo
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Department = user.Department,
                Phone = user.Phone
            };
        }
    }


}
