using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders; // Need this for IOrderRepository
using KafkaProducer.Avro.Generated;
using KafkaProducer.Consumer;
using KafkaProducer.Topic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.SignalR.Client;
using Core.Interfaces.AdminDashboard;

namespace KafkaProducer.Consumer.Services
{
    public class OrderConsumerService : BackgroundService
    {
        private readonly ILogger<OrderConsumerService> _logger;
        private readonly IKafkaConsumerFactory _consumerFactory;
        private readonly IServiceScopeFactory _scopeFactory;
        private HubConnection _hubConnection;

        public OrderConsumerService(
            ILogger<OrderConsumerService> logger,
            IKafkaConsumerFactory consumerFactory,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _consumerFactory = consumerFactory;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Order Consumer Service is starting...");
            string topicName = TopicNameEnum.CreateOrderTopic.GetEnumDescription();

            if (string.IsNullOrEmpty(topicName))
            {
                _logger.LogError("Kafka topic is not configured. Service stopping.");
                return;
            }

            _hubConnection = new HubConnectionBuilder()
            .WithUrl("http://localhost:8080/hubs/seller") // Ensure port matches your API
            .WithAutomaticReconnect()
            .Build();

            try
            {
                await _hubConnection.StartAsync();
                _logger.LogInformation("✅ Consumer connected to SignalR Hub");
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"⚠️ SignalR Connect Failed: {ex.Message}");
            }

            await Task.Run(async () =>
            {
                // Create Consumer (Listening for Avro OrderEvent)
                using var consumer = _consumerFactory.CreateBuilder<string, OrderEvent>().Build();
                consumer.Subscribe(topicName);
                _logger.LogInformation($"Subscribed to topic: {topicName}");

                try
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        // 1. Listen for Message
                        var result = consumer.Consume(cancellationToken);
                        if (result != null)
                        {
                            // STEP A: Get the Event Data FIRST
                            var orderEvent = result.Message.Value;

                            // STEP B: Open the Scope IMMEDIATELY
                            using (var scope = _scopeFactory.CreateScope())
                            {
                                var orderRepo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
                                var productRepo = scope.ServiceProvider.GetRequiredService<IProductRepository>();

                                // STEP C: CHECK STATUS 
                                var currentStatus = await orderRepo.GetOrderStatusAsync(orderEvent.OrderId);

                                if (currentStatus == 4) // 4 = Cancelled
                                {
                                    _logger.LogWarning($"⚠️ Order {orderEvent.OrderId} was Cancelled by Cleanup Service. Skipping stock deduction.");
                                    consumer.Commit(result); // Mark message as read
                                    continue; // Skip the rest, go to next message
                                }

                                // STEP D: Process Stock (Only if not cancelled)
                                _logger.LogInformation($"✅ Received Valid Order: {orderEvent.OrderId} | Updating SQL Stock...");

                                // We use this Dictionary to Group items by Seller ID for notifications
                                var sellerGroups = new Dictionary<int, List<OrderItemDetail>>();

                                if (orderEvent.Items != null)
                                {
                                    foreach (var item in orderEvent.Items)
                                    {
                                        // 1. Decrease Stock
                                        _logger.LogInformation($"-- Decreasing Stock for ProductId: {item.ProductId}, Quantity: {item.Quantity}");
                                        await orderRepo.DecreaseStockAsync(item.ProductId, item.Quantity);

                                        var sellerId = await productRepo.GetSellerIdByProductIdAsync(item.ProductId);
                                        if (!sellerGroups.ContainsKey(sellerId))
                                        {
                                            sellerGroups[sellerId] = new List<OrderItemDetail>();
                                        }
                                        sellerGroups[sellerId].Add(item);
                                    }
                                }

                                _logger.LogInformation($"Stock Updated for Order {orderEvent.OrderId}.");

                                if (_hubConnection.State == HubConnectionState.Connected)
                                {
                                    foreach (var group in sellerGroups)
                                    {
                                        int currentSellerId = group.Key;
                                        var myItems = group.Value;

                                        // Calculate total (using double because Avro UnitPrice is double)
                                        double sellerTotal = myItems.Sum(x => x.Quantity * x.UnitPrice);

                                        var notificationPayload = new
                                        {
                                            OrderId = orderEvent.OrderId,
                                            OrderDate = orderEvent.OrderDate,
                                            Customer = new
                                            {
                                                Name = $"{orderEvent.ShippingAddress.FirstName} {orderEvent.ShippingAddress.LastName}",
                                                Phone = orderEvent.ShippingAddress.Phone,
                                                Email = orderEvent.ShippingAddress.Email,
                                                Address = $"{orderEvent.ShippingAddress.AddressLine1}, {orderEvent.ShippingAddress.City}, {orderEvent.ShippingAddress.State}, {orderEvent.ShippingAddress.PostalCode}"
                                            },
                                            Items = myItems.Select(i => new
                                            {
                                                ProductId = i.ProductId,
                                                Quantity = i.Quantity,
                                                UnitPrice = i.UnitPrice,
                                                Total = i.Quantity * i.UnitPrice
                                            }).ToList(),
                                            TotalAmount = sellerTotal,
                                            Status = "New"
                                        };

                                        // 4. Send Notification
                                        await _hubConnection.InvokeAsync("NotifySeller", currentSellerId.ToString(), notificationPayload);

                                        _logger.LogInformation($"📡 Full Notification sent to Seller {currentSellerId} for Order {orderEvent.OrderId}");
                                    }
                                }
                            }

                            // 4. Commit Offset
                            consumer.Commit(result);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Consumer stopping due to cancellation.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled error in consumer loop.");
                }
                finally
                {
                    consumer.Unsubscribe();
                    consumer.Close();
                    _logger.LogInformation("Kafka consumer unsubscribed and closed.");
                }
            }, cancellationToken);
        }
    }
}