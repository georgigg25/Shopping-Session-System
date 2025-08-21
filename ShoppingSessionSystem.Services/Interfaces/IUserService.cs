using ShoppingSessionSystem.Services.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserInfo> GetUserDetailsAsync(int userId);
    }

}
