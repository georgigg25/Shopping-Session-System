using ShoppingSessionSystem.Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Interfaces.Order
{
    public interface IOrderRepository : IBaseRepository<Models.Order, OrderFilter, OrderUpdate>
    {
        Task<Models.Order> GetUserOrderForSession(int userId, int sessionId);
        Task AddProductToOrder(int orderId, int productId, int quantity);
        Task RemoveProductFromOrder(int orderId, int productId);
        Task UpdateProductQuantity(int orderId, int productId, int newQuantity);
        Task AddProductToOrderAsync(int orderId, int productId, int quantity);

    }

}
