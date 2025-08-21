using ShoppingSessionSystem.Models;
using ShoppingSessionSystem.Repository.Interfaces.Order;
using ShoppingSessionSystem.Repository.Interfaces.Session;
using ShoppingSessionSystem.Repository.Interfaces.User;
using ShoppingSessionSystem.Services.DTOs.Order;
using ShoppingSessionSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserService _userService;


        public OrderService(
            IOrderRepository orderRepository,
            ISessionRepository sessionRepository,
            IUserRepository userRepository)
        {
            _orderRepository = orderRepository;
            _sessionRepository = sessionRepository;
            _userRepository = userRepository;
        }

        public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
        {
            var session = await _sessionRepository.RetrieveAsync(request.SessionId);
            if (session == null || session.Status != "Active")
            {
                return new OrderResponse
                {
                    Success = false,
                    ErrorMessage = "Session not available"
                };
            }

            var existingOrder = await _orderRepository.GetUserOrderForSession(request.UserId, request.SessionId);
            if (existingOrder != null)
            {
                return new OrderResponse
                {
                    Success = false,
                    ErrorMessage = "User already has an order in this session"
                };
            }

            var orderId = await _orderRepository.CreateAsync(new Order
            {
                Owner = new User { UserId = request.UserId },
            });

            return new OrderResponse
            {
                Success = true,
                OrderId = orderId
            };
        }

        public async Task<OrderResponse> AddProductToOrderAsync(AddProductToOrderRequest request)
        {
            var order = await _orderRepository.RetrieveAsync(request.OrderId);
            if (order == null)
            {
                return new OrderResponse
                {
                    Success = false,
                    ErrorMessage = "Order not found"
                };
            }

            await _orderRepository.AddProductToOrderAsync(request.OrderId, request.ProductId, request.Quantity);
            return new OrderResponse { Success = true };
        }

        public async Task<OrderInfo> GetOrderDetailsAsync(int orderId)
        {
            var order = await _orderRepository.RetrieveAsync(orderId);
            var user = await _userRepository.RetrieveAsync(order.Owner.UserId);

            return new OrderInfo
            {
                OrderId = order.OrderId,
                UserId = user.UserId,
                UserName = user.Name,
                SessionId = order.SessionId,
                Products = order.Products.Select(p => new OrderProductInfo
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Quantity = p.Quantity,
                    Price = p.Price,
                    TotalPrice = p.Price * p.Quantity
                }).ToList(),
                OrderTotal = order.Products.Sum(p => p.Price * p.Quantity)
            };
        }

        public async Task<List<OrderInfo>> GetSessionOrdersAsync(int sessionId)
        {
            var filter = new OrderFilter { SessionId = sessionId };
            var orders = await _orderRepository.RetrieveCollectionAsync(filter).ToListAsync();

            var result = new List<OrderInfo>();
            foreach (var order in orders)
            {
                var user = await _userService.GetUserDetailsAsync(order.Owner.UserId);
                var orderDetails = await GetOrderDetailsAsync(order.OrderId);

                result.Add(new OrderInfo
                {
                    OrderId = order.OrderId,
                    UserId = order.Owner.UserId,
                    UserName = user.Name,
                    SessionId = order.SessionId,
                    OrderTotal = orderDetails.OrderTotal,
                    Products = orderDetails.Products
                });
            }

            return result;
        }



        public Task<OrderResponse> AddProductToOrderAsync(int orderId, AddProductToOrderRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
