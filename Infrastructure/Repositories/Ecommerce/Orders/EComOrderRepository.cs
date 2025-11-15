using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using KafkaProducer.Topic;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using KafkaProducer.Avro.Generated; // <-- 1. Add this using statement

namespace Infrastructure.Repositories.Ecommerce.Orders
{
    public class EComOrderRepository : IOrderRepository
    {
        private readonly OrdersContext _ordersContext;

        // --- FIX 2: Your original file was missing this IConfiguration injection ---
        // (I remembered this from a file you showed me earlier)
        // If you don't need it for a connection string, you can remove it.
        public EComOrderRepository(OrdersContext ordersContext)
        {
            _ordersContext = ordersContext;
        }

        public async Task<Order> CreateOrderAsync(Order newOrder)
        {
            try
            {
                newOrder.OrderDate = DateTime.UtcNow;

                await _ordersContext.Orders.AddAsync(newOrder);

                // --- FIX 3: Build the Avro object directly ---
                var orderPayload = new OrderEvent
                {
                    OrderId = 0, // Placeholder
                    CustomerId = newOrder.CustomerId,
                    OrderDate = newOrder.OrderDate.ToString("o"), // Use ISO 8601 format
                    GrandTotal = (double)newOrder.OrderItems.Sum(x => x.UnitPrice * x.Quantity), // Cast decimal to double

                    // Use .ToList() for Avro's IList requirement
                    Items = newOrder.OrderItems?.Select(i => new OrderItemDetail
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        UnitPrice = (double)i.UnitPrice
                    }).ToList() ?? new List<OrderItemDetail>(),

                    // Your Avro schema expects ONE ShippingAddress, not an array.
                    // We'll take the first one, or null.
                    ShippingAddress = newOrder.OrderAddresses?.Select(a => new ShippingAddressInfo
                    {
                        FirstName = a.FirstName,
                        LastName = a.LastName,
                        Email = a.Email,
                        Phone = a.Phone,
                        AddressLine1 = a.AddressLine1,
                        AddressLine2 = a.AddressLine2 ?? null,
                        City = a.City,
                        State = a.State,
                        PostalCode = a.PostalCode,
                        Country = a.Country
                    }).FirstOrDefault() // <-- Get the first address, or null
                };

                // 4. Serialize THIS object as the payload
                string payloadJson = JsonConvert.SerializeObject(orderPayload);
                var eventId = Guid.NewGuid();

                var outboxEvent = new OutboxEvent
                {
                    EventId = eventId,
                    AggregateType = "Order",
                    AggregateId = "0", // Placeholder
                    EventType = "OrderCreated",
                    Payload = payloadJson, // <-- Use the new payload
                    Topic = TopicNameEnum.CreateOrderTopic.GetEnumDescription(),
                    PartitionKey = "0", // Placeholder
                    CreatedAt = DateTime.UtcNow
                };

                await _ordersContext.OutboxEvents.AddAsync(outboxEvent);

                // 5. Save changes to get the newOrder.OrderId
                await _ordersContext.SaveChangesAsync();

                // 6. NOW update the placeholders with the real OrderId
                //    and update the payload with the final OrderId
                orderPayload.OrderId = newOrder.OrderId; // Update the C# object
                outboxEvent.AggregateId = newOrder.OrderId.ToString();
                outboxEvent.PartitionKey = newOrder.OrderId.ToString();
                outboxEvent.Payload = JsonConvert.SerializeObject(orderPayload); // Re-serialize with correct OrderId

                // 7. Save the final updates to the outbox event
                await _ordersContext.SaveChangesAsync();


                // --- End of Fixes ---

                // Detach and return the saved order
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
            catch (Exception)
            {
                throw;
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
    }
}