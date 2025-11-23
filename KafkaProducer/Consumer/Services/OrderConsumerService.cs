using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders; // Need this for IOrderRepository
using KafkaProducer.Avro.Generated;
using KafkaProducer.Consumer;
using KafkaProducer.Topic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KafkaProducer.Consumer.Services
{
    public class OrderConsumerService : BackgroundService
    {
        private readonly ILogger<OrderConsumerService> _logger;
        private readonly IKafkaConsumerFactory _consumerFactory;
        private readonly IServiceScopeFactory _scopeFactory;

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

                            // STEP B: Open the Scope IMMEDIATELY (We need DB access to check status)
                            using (var scope = _scopeFactory.CreateScope())
                            {
                                var orderRepo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();

                                // STEP C: CHECK STATUS (The Fix)
                                // We check the DB *before* we do anything else.
                                // Note: You need to implement GetOrderStatusAsync in your Repo if you haven't yet.
                                var currentStatus = await orderRepo.GetOrderStatusAsync(orderEvent.OrderId);

                                if (currentStatus == 4) // 4 = Cancelled
                                {
                                    _logger.LogWarning($"⚠️ Order {orderEvent.OrderId} was Cancelled by Cleanup Service. Skipping stock deduction.");
                                    consumer.Commit(result); // Mark message as read
                                    continue; // Skip the rest, go to next message
                                }

                                // STEP D: Process Stock (Only if not cancelled)
                                _logger.LogInformation($"✅ Received Valid Order: {orderEvent.OrderId} | Updating SQL Stock...");

                                if (orderEvent.Items != null)
                                {
                                    foreach (var item in orderEvent.Items)
                                    {
                                        await orderRepo.DecreaseStockAsync(item.ProductId, item.Quantity);
                                    }
                                }

                                _logger.LogInformation($"Stock Updated for Order {orderEvent.OrderId}.");
                            }

                            // 4. Commit Offset (After scope is closed and work is done)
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