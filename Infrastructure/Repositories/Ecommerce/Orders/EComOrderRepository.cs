using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Infrastructure.Repositories.Ecommerce.Orders
{
    public class EComOrderRepository : IOrderRepository
    {
        private readonly OrdersDbContext _ordersDbContext;
        private readonly string _connectionString;


        public EComOrderRepository(OrdersDbContext ordersDbContext, IConfiguration config)
        {
            _ordersDbContext = ordersDbContext;
            _connectionString = ordersDbContext.Database.GetConnectionString()!;
        }

        public async Task<Order> CreateOrderAsync(Order newOrder)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var tx = conn.BeginTransaction();

            try
            {
                // (1) Insert Order via Dapper
                long orderId = await conn.ExecuteScalarAsync<long>(@"
            INSERT INTO Orders (CustomerId, OrderDate, OrderStatusId, PaymentMethodId,
                                PaymentStatusId, ShippingAmount, ShippingMethod, TrackingNumber, Notes)
            OUTPUT INSERTED.OrderId
            VALUES (@CustomerId, SYSUTCDATETIME(), @OrderStatusId, @PaymentMethodId,
                    @PaymentStatusId, @ShippingAmount, @ShippingMethod, @TrackingNumber, @Notes)",
                    new
                    {
                        newOrder.CustomerId,
                        newOrder.OrderStatusId,
                        newOrder.PaymentMethodId,
                        newOrder.PaymentStatusId,
                        newOrder.ShippingAmount,
                        newOrder.ShippingMethod,
                        newOrder.TrackingNumber,
                        newOrder.Notes
                    },
                    tx);

                newOrder.OrderId = orderId;

                // (2) Insert Outbox
                var eventId = Guid.NewGuid();
                var payloadJson = JsonConvert.SerializeObject(new
                {
                    eventId,
                    eventType = "OrderPlaced",
                    occurredAt = DateTime.UtcNow,
                    order = new
                    {
                        orderId,
                        newOrder.CustomerId,
                        items = newOrder.OrderItems.Select(x => new {
                            x.ProductId,
                            x.Quantity,
                            Price = x.UnitPrice
                        }),
                        totalAmount = newOrder.OrderItems.Sum(x => x.UnitPrice * x.Quantity),
                        shippingMethod = newOrder.ShippingMethod,
                        shippingAmount = newOrder.ShippingAmount,
                        paymentStatus = newOrder.PaymentStatusId
                    }
                });


                await conn.ExecuteAsync(@"
            INSERT INTO Outbox.OutboxEvents
            (EventId, AggregateType, AggregateId, EventType, Payload, Topic, PartitionKey, Status)
            VALUES (@EventId, 'Order', @OrderId, 'OrderPlaced', @Payload, 'order.placed.evt', @CustomerId, 0)",
                    new
                    {
                        EventId = eventId,
                        OrderId = orderId,
                        Payload = payloadJson,
                        CustomerId = newOrder.CustomerId
                    },
                    tx);

                tx.Commit();

                return newOrder;
            }
            catch (Exception)
            {
                tx.Rollback();
                throw;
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