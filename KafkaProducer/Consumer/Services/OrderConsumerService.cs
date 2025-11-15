using Core.Entities.Ecommerce.Data.OrdersDb;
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
        private readonly IServiceScopeFactory _scopeFactory; // <-- Add this

        public OrderConsumerService(
            ILogger<OrderConsumerService> logger,
            IKafkaConsumerFactory consumerFactory,
            IServiceScopeFactory scopeFactory) // <-- Add this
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

            await Task.Run(() =>
            {
                using var consumer = _consumerFactory.CreateBuilder<string, OrderEvent>().Build();
                consumer.Subscribe(topicName);
                _logger.LogInformation($"Subscribed to topic: {topicName}");

                try
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        var result = consumer.Consume(cancellationToken);
                        if (result != null)
                        {
                            _logger.LogInformation($"✅ Received order with key: {result.Message.Key}");

                            // --- FIX: Use IServiceScopeFactory to access DbContext safely ---
                            using var scope = _scopeFactory.CreateScope();
                            var dbContext = scope.ServiceProvider.GetRequiredService<OrdersContext>();

                            // Example: save something to OrdersContext
                            // await dbContext.Orders.AddAsync(...);
                            // await dbContext.SaveChangesAsync();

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
