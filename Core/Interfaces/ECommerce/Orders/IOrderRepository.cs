using Core.Ecommerce.Data.OrdersDb;
using Core.Entities.Ecommerce.Data.OrdersDb;


namespace Core.Interfaces.Ecommerce.Orders
{
    public interface IOrderRepository
    {    
        Task<Order> CreateOrderAsync(Order newOrder);

        Task<bool> UpdateOrderStatusAsync(long orderId, int newOrderStatusId, string changedBy);
    }
}