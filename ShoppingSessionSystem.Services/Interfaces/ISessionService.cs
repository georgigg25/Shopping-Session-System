using ShoppingSessionSystem.Services.DTOs.Order;
using ShoppingSessionSystem.Services.DTOs.Session;
using ShoppingSessionSystem.Services.DTOs.Shop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<SessionResponse> CreateSessionAsync(CreateSessionRequest request);
        Task<SessionResponse> CloseSessionAsync(CloseSessionRequest request);
        Task<SessionInfo> GetSessionDetailsAsync(int sessionId);
        Task<GetAllSessionsResponse> GetActiveSessionsAsync();
        Task<List<OrderInfo>> GetSessionOrdersAsync(int sessionId);
    }
}
