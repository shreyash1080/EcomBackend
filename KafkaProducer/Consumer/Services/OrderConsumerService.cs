using Confluent.Kafka;
using KafkaProducer.Configuration;
using KafkaProducer.Consumer;
using KafkaProducer.Avro.Generated;
using KafkaProducer.Topic;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace API.BackgroundServices
{
    public class OrderConsumerService : BackgroundService
    {
        private readonly ILogger<OrderConsumerService> _logger;
        private readonly IKafkaConsumerFactory<string, OrderEvent> _consumerFactory;
        private readonly KafkaConfig _kafkaConfig;

        public OrderConsumerService(
            ILogger<OrderConsumerService> logger,
            IKafkaConsumerFactory<string, OrderEvent> consumerFactory,
            KafkaConfig kafkaConfig)
        {
            _logger = logger;
            _consumerFactory = consumerFactory;
            _kafkaConfig = kafkaConfig;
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
                using var consumer = _consumerFactory.CreateConsumer();
                consumer.Subscribe(topicName);
                _logger.LogInformation($"Subscribed to topic: {topicName} with Group ID: {_kafkaConfig.Consumer.GroupId}");

                try
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        var result = consumer.Consume(cancellationToken);
                        if (result != null)
                        {
                            // Key is now string, not Avro object
                            _logger.LogInformation($"✅ Received order with key: {result.Message.Key}");

                            // TODO: Process the message (e.g., save to DB)
                            // ProcessOrder(result.Message.Value);

                            // Commit offset manually if EnableAutoCommit = false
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
