using ShoppingSessionSystem.Services.DTOs.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);
        Task<OrderResponse> AddProductToOrderAsync(int orderId, AddProductToOrderRequest request);
        Task<OrderInfo> GetOrderDetailsAsync(int orderId);
        Task<List<OrderInfo>> GetSessionOrdersAsync(int sessionId);
    }
}
