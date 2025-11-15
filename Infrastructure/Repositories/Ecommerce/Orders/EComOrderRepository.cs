using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using KafkaProducer.Topic;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Infrastructure.Repositories.Ecommerce.Orders
{
    public class EComOrderRepository : IOrderRepository
    {
        private readonly OrdersContext _ordersContext;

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

                var eventId = Guid.NewGuid();
                var outboxPayload = new
                {
                    eventId,
                    eventType = "OrderCreated",
                    occurredAt = DateTime.UtcNow,
                    order = new
                    {
                        customerId = newOrder.CustomerId,
                        orderDate = newOrder.OrderDate,
                        items = newOrder.OrderItems?.Select(i => new
                        {
                            i.ProductId,
                            i.Quantity,
                            i.UnitPrice,
                            discount = i.DiscountAmount,
                            tax = i.TaxAmount
                        }).ToList(),
                        addresses = newOrder.OrderAddresses?.Select(a => new
                        {
                            a.FirstName,
                            a.LastName,
                            a.Email,
                            a.Phone,
                            a.AddressLine1,
                            a.AddressLine2,
                            a.City,
                            a.State,
                            a.PostalCode,
                            a.Country
                        }).ToList(),
                        paymentStatus = newOrder.PaymentStatusId,
                        newOrder.ShippingMethod,
                        newOrder.ShippingAmount
                    }
                };

                string payloadJson = JsonConvert.SerializeObject(outboxPayload);

                var outboxEvent = new OutboxEvent
                {
                    EventId = eventId,
                    AggregateType = "Order",
                    AggregateId = "0",
                    EventType = "OrderCreated",
                    Payload = payloadJson,
                    Topic = TopicNameEnum.CreateOrderTopic.GetEnumDescription(),
                    PartitionKey = "0",
                    CreatedAt = DateTime.UtcNow
                };

                await _ordersContext.OutboxEvents.AddAsync(outboxEvent);

                // Save changes BEFORE setting AggregateId (EF will generate the OrderId)
                await _ordersContext.SaveChangesAsync();

                outboxEvent.AggregateId = newOrder.OrderId.ToString();
                outboxEvent.PartitionKey = newOrder.OrderId.ToString();

                await _ordersContext.SaveChangesAsync();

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
