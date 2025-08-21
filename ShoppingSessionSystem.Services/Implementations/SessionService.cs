using ShoppingSessionSystem.Models;
using ShoppingSessionSystem.Repository.Interfaces.Session;
using ShoppingSessionSystem.Repository.Interfaces.Shop;
using ShoppingSessionSystem.Repository.Interfaces.User;
using ShoppingSessionSystem.Services.DTOs.Order;
using ShoppingSessionSystem.Services.DTOs.Session;
using ShoppingSessionSystem.Services.DTOs.Shop;
using ShoppingSessionSystem.Services.Helpers;
using ShoppingSessionSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Implementations
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IShopRepository _shopRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserService _userService;
        private readonly IOrderService _orderService;

        public SessionService(
            ISessionRepository sessionRepository,
            IShopRepository shopRepository,
            IUserRepository userRepository)
        {
            _sessionRepository = sessionRepository;
            _shopRepository = shopRepository;
            _userRepository = userRepository;
        }

        public async Task<SessionResponse> CreateSessionAsync(CreateSessionRequest request)
        {
            if (!SessionHelper.IsValidSessionPeriod(request.Deadline))
            {
                return new SessionResponse
                {
                    Success = false,
                    ErrorMessage = "Deadline must be at least 1 hour in the future"
                };
            }

            var activeSessions = await _sessionRepository.GetActiveSessions();
            if (SessionHelper.HasActiveSessionConflict(request.ShopId, request.Deadline, activeSessions))
            {
                return new SessionResponse
                {
                    Success = false,
                    ErrorMessage = "Shop already has an active session"
                };
            }

            var sessionId = await _sessionRepository.CreateAsync(new ShoppingSession
            {
                Owner = new User { UserId = request.OwnerId },
                CurrentShop = new Shop { ShopId = request.ShopId },
                Deadline = request.Deadline,
                MinimumPrice = request.MinimumPrice,
                Status = "Active"
            });

            return new SessionResponse
            {
                Success = true,
                SessionId = sessionId
            };
        }

        public async Task<SessionResponse> CloseSessionAsync(CloseSessionRequest request)
        {
            var session = await _sessionRepository.RetrieveAsync(request.SessionId);
            if (session == null)
            {
                return new SessionResponse
                {
                    Success = false,
                    ErrorMessage = "Session not found"
                };
            }

            if (session.Owner.UserId != request.RequestedByUserId)
            {
                return new SessionResponse
                {
                    Success = false,
                    ErrorMessage = "Only session owner can close the session"
                };
            }

            var success = await _sessionRepository.CloseSession(request.SessionId);
            return new SessionResponse
            {
                Success = success,
                ErrorMessage = success ? null : "Failed to close session"
            };
        }

        public async Task<SessionInfo> GetSessionDetailsAsync(int sessionId)
        {
            var session = await _sessionRepository.RetrieveAsync(sessionId);
            var owner = await _userRepository.RetrieveAsync(session.Owner.UserId);
            var shop = await _shopRepository.RetrieveAsync(session.CurrentShop.ShopId);
            var total = await _sessionRepository.CalculateSessionTotal(sessionId);

            return new SessionInfo
            {
                SessionId = session.SessionId,
                OwnerId = owner.UserId,
                OwnerName = owner.Name,
                ShopId = shop.ShopId,
                ShopName = shop.ShopName,
                Deadline = session.Deadline,
                MinimumPrice = session.MinimumPrice,
                Status = session.Status,
                CurrentTotal = total
            };
        }

        public async Task<GetAllSessionsResponse> GetActiveSessionsAsync()
        {
            var sessions = await _sessionRepository.GetActiveSessions();
            var result = new List<SessionInfo>();

            foreach (var session in sessions)
            {
                result.Add(await GetSessionDetailsAsync(session.SessionId));
            }

            return new GetAllSessionsResponse
            {
                Sessions = result,
                TotalCount = result.Count
            };
        }
        public async Task<SessionOrdersResponse> GetSessionOrdersAsync(int sessionId)
        {
            try
            {
                var orders = await _orderService.GetSessionOrdersAsync(sessionId);
                var response = new SessionOrdersResponse
                {
                    Success = true,
                    Orders = new List<SessionOrderDto>()
                };

                foreach (var order in orders)
                {
                    var user = await _userService.GetUserDetailsAsync(order.UserId);
                    response.Orders.Add(new SessionOrderDto
                    {
                        OrderId = order.OrderId,
                        UserName = user.Name,
                        OrderTotal = order.OrderTotal
                    });
                }

                return response;
            }
            catch (Exception ex)
            {
                return new SessionOrdersResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        Task<List<OrderInfo>> ISessionService.GetSessionOrdersAsync(int sessionId)
        {
            throw new NotImplementedException();
        }
    }


}
