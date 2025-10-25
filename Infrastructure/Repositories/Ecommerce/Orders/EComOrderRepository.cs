using Core.Ecommerce.Data.OrdersDb;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Ecommerce.Orders
{
    public class EComOrderRepository : IOrderRepository
    {
        private readonly string _connectionString;
        private readonly OrdersDbContext _ordersDbContext;

        public EComOrderRepository(string connectionString, OrdersDbContext ordersDbContext)
        {
            _connectionString = connectionString;
            _ordersDbContext = ordersDbContext;
        }

        public Task<Order> CreateOrderAsync(Order newOrder)
        {
            try
            {
                _ordersDbContext.Orders.Add(newOrder);
                _ordersDbContext.SaveChanges();
                return Task.FromResult(newOrder);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the order.", ex);
                //Logger
            }
        }
        public async Task<bool> UpdateOrderStatusAsync(long orderId, int newOrderStatusId, string changedBy)
        {
            try
            {
                var order = await _ordersDbContext.Orders.FindAsync(orderId);

                if (order == null)
                {
                    return false;
                }

                order.OrderStatusId = (byte)newOrderStatusId;


                var historyRecord = new OrderStatusHistory
                {
                    OrderId = orderId,
                    OrderStatusId = (byte)newOrderStatusId,
                    StatusDate = DateTime.UtcNow,
                    ChangedBy = changedBy,
                    Notes = $"Status updated."
                };
                _ordersDbContext.OrderStatusHistories.Add(historyRecord);

                await _ordersDbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the order status.", ex);
                //Logger
            }
        }
    }
}