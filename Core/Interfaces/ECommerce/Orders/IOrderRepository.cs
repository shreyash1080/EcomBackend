using Core.Ecommerce.Data.OrdersDb;
using Core.Entities.Ecommerce.Data.OrdersDb;


namespace Core.Interfaces.Ecommerce.Orders
{
    public interface IOrderRepository
    {

        //Task<VwOrderSummary> GetOrderSummaryAsync(long orderId);

 
        //Task<IEnumerable<VwOrderSummary>> GetOrdersForCustomerAsync(long customerId);

    
        Task<Order> CreateOrderAsync(Order newOrder);

        Task<bool> UpdateOrderStatusAsync(long orderId, int newOrderStatusId, string changedBy);
    }
}