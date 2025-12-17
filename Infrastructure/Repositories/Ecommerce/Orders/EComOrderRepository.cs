using Core.Entities.Ecommerce;
using Core.Entities.Ecommerce.data;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using Dapper;
using KafkaProducer.Avro.Generated;
using KafkaProducer.Topic;
using Microsoft.Data.SqlClient; // Required for Raw SQL
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // To get Connection String
using Newtonsoft.Json;
using StackExchange.Redis;
using System.Data;
using Order = Core.Entities.Ecommerce.Data.OrdersDb.Order;

namespace Infrastructure.Repositories.Ecommerce.Orders
{
    public class EComOrderRepository : IOrderRepository
    {
        private readonly OrdersContext _ordersContext;
        private readonly string _connectionString;

        // Inject IConfiguration to get the connection string for Raw SQL
        public EComOrderRepository(OrdersContext ordersContext, IConfiguration configuration)
        {
            _ordersContext = ordersContext;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> GetStockQuantityAsync(long productId)
        {
            string query = "SELECT Stock FROM [ProductDb].[dbo].[Products] WHERE Id = @Id";

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand(query, connection))
                {
                    // Use parameters to prevent SQL Injection (always!)
                    command.Parameters.Add(new SqlParameter("@Id", productId));

                    // ExecuteScalar is efficient because we only want 1 value (the Int)
                    var result = await command.ExecuteScalarAsync();

                    // Handle null (Product not found)
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }

                    return 0; // Default to 0 if product doesn't exist
                }
            }
        }

        // Add this method inside EComOrderRepository class
        public async Task DecreaseStockAsync(long productId, int quantity)
        {
            // FIX 1: Add "AND Stock >= @Qty"
            // This ensures the update ONLY happens if we have enough items.
            string query = @"
                            UPDATE [ProductDb].[dbo].[Products] 
                            SET Stock = Stock - @Qty 
                            WHERE Id = @Id AND Stock >= @Qty";

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@Id", productId));
                    command.Parameters.Add(new SqlParameter("@Qty", quantity));

                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    if (rowsAffected == 0)
                    {

                        Console.WriteLine($"CRITICAL: SQL prevented negative stock for Product {productId}. Stock update skipped.");
                    }
                }
            }
        }

        public async Task<Order> CreateOrderWithOutboxAsync(Order newOrder, OutboxEvent outboxEvent)
        {
            // START SQL TRANSACTION (EF Core)
            // Note: We stick to EF here because saving complex object graphs (Order + Items + Address) 
            // is much harder and error-prone in Raw SQL.
            using var transaction = _ordersContext.Database.BeginTransaction();
            try
            {
                newOrder.OrderDate = DateTime.UtcNow;
                foreach (var item in newOrder.OrderItems)
                {
                    item.SellerId = await GetSellerIdByProductIdAsync(item.ProductId);
                }

                // 1. Save Order
                await _ordersContext.Orders.AddAsync(newOrder);
                await _ordersContext.SaveChangesAsync();

                // 2. Update Outbox with the real Order ID
                outboxEvent.AggregateId = newOrder.OrderId.ToString();
                outboxEvent.PartitionKey = newOrder.OrderId.ToString();

                // Update Payload with real OrderID
                dynamic payloadObj = JsonConvert.DeserializeObject(outboxEvent.Payload);
                payloadObj.OrderId = newOrder.OrderId;
                outboxEvent.Payload = JsonConvert.SerializeObject(payloadObj);

                // 3. Save Outbox
                await _ordersContext.OutboxEvents.AddAsync(outboxEvent);
                await _ordersContext.SaveChangesAsync();

                // 4. Commit Transaction
                await transaction.CommitAsync();

                // Return Detached Order for UI (Using EF for easy eager loading)
                var savedOrderId = newOrder.OrderId;
                var detachedOrder = await _ordersContext.Orders
                    .AsNoTracking()
                    .Include(o => o.OrderItems)
                    .Include(o => o.OrderAddresses)
                    .Include(o => o.OrderStatus)
                    .Include(o => o.PaymentMethod)
                    .Include(o => o.PaymentStatus)
                    .FirstOrDefaultAsync(o => o.OrderId == savedOrderId);

                return detachedOrder;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task<int?> GetSellerIdByProductIdAsync(long productId)
        {
            var query = "SELECT UserId FROM [ProductDb].[dbo].[Products] WHERE Id = @Id";
            var con = new SqlConnection(_connectionString);
            await con.OpenAsync();
            using (var command = new SqlCommand(query, con))
            {
                command.Parameters.Add(new SqlParameter("@Id", productId));
                var result = await command.ExecuteScalarAsync();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                return null;
            }


        }

        public async Task<bool> UpdateOrderStatusAsync(long orderId, int newOrderStatusId, string changedBy)
        {
            try
            {
                var order = await _ordersContext.Orders.FindAsync(orderId);
                if (order == null) return false;

                order.OrderStatusId = (byte)newOrderStatusId;

                var historyRecord = new OrderStatusHistory
                {
                    OrderId = orderId,
                    OrderStatusId = (byte)newOrderStatusId,
                    StatusDate = DateTime.UtcNow,
                    ChangedBy = changedBy,
                    Notes = "Status updated."
                };

                await _ordersContext.OrderStatusHistories.AddAsync(historyRecord);
                await _ordersContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the order status.", ex);
            }
        }


        public async Task<int> GetOrderStatusAsync(long orderId)
        {
            var statusId = await _ordersContext.Orders
                .AsNoTracking()
                .Where(o => o.OrderId == orderId)
                .Select(o => o.OrderStatusId)
                .FirstOrDefaultAsync();

            return statusId;
        }

        public async Task<IEnumerable<Order>> GetOrdersBySeller(int sellerId, int[] whitelistStatuses)
        {
            return await _ordersContext.Orders
                                     .Include(o => o.OrderItems)
                                     .Include(o => o.OrderAddresses)
                                     .Where(o => o.OrderItems.Any(i => i.SellerId == sellerId))
                                     .Where(o => whitelistStatuses.Contains(o.OrderStatusId))
                                     .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatus(long orderId, byte orderStatusId)
        {
            var order = await _ordersContext.Orders.FindAsync(orderId);
            if (order == null) return false;
            order.OrderStatusId = orderStatusId;
            await _ordersContext.SaveChangesAsync();
            return true;
        }

        public async Task<Order> GetOrderByIdAsync(long orderId)
        {
            var order = await _ordersContext.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.OrderAddresses)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
            return order;
        }


        public async Task<(List<Order> Orders, List<OrderItemWithProduct> Items, List<OrderAddress> Addresses)> GetOrdersWithDetailsAsync(long customerId)
        {
            using var connection = _ordersContext.Database.GetDbConnection();
            await connection.OpenAsync();

            using var multi = await connection.QueryMultipleAsync(
                "sp_GetFullOrders_ByCustomer",
                new { CustomerId = customerId },
                commandType: CommandType.StoredProcedure
            );

            var orders = (await multi.ReadAsync<Order>()).ToList();
            var items = (await multi.ReadAsync<OrderItemWithProduct>()).ToList();
            var addresses = (await multi.ReadAsync<OrderAddress>()).ToList();

            return (orders, items, addresses);
        }


        //Added Rating here cause related to order--once order deliver add rating
        public async Task<bool> AddProductRatingAsync(ProductReview rating)
        {
            await _ordersContext.ProductReviews.AddAsync(rating);
            var result = await _ordersContext.SaveChangesAsync();
            return result > 0;
        }
    }
}