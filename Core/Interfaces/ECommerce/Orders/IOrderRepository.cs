using Core.Entities.Ecommerce;
using Core.Entities.Ecommerce.Data.OrdersDb;
using System.Threading.Tasks;

namespace Core.Interfaces.Ecommerce.Orders
{
    public interface IOrderRepository
    {
        Task<int> GetStockQuantityAsync(long productId);
        Task<Order> CreateOrderWithOutboxAsync(Order newOrder, OutboxEvent outboxEvent);

        Task<bool> UpdateOrderStatusAsync(long orderId, int newOrderStatusId, string changedBy);
        Task DecreaseStockAsync(long productId, int quantity);
        Task<int> GetOrderStatusAsync(long orderId);

        Task<IEnumerable<Order>> GetOrdersBySeller(int sellerId, int[] whitelistStatuses);
        Task<bool> UpdateOrderStatus(long orderId, byte orderStatusId);

        Task<Order> GetOrderByIdAsync(long orderId);

        Task<(List<Order> Orders, List<OrderItemWithProduct> Items, List<OrderAddress> Addresses)> GetOrdersWithDetailsAsync(long customerId);

        Task<bool> AddProductRatingAsync(ProductReview rating);
    }
}