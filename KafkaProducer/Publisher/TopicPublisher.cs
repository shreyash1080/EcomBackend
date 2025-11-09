using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using KafkaProducer.Configuration;
using KafkaProducer.Topic;
using Microsoft.Extensions.Logging;
using Microsoft.Graph.Models;

namespace KafkaProducer.Publisher
{
    public class TopicPublisher : ITopicPublisher, IDisposable
    {
        private readonly IProducer<string, byte[]> _producer;
        private readonly KafkaConfig _kafkaConfig;
        private readonly ILogger<TopicPublisher> _logger;
        private readonly ISchemaRegistryClient _schemaRegistryClient;


        public TopicPublisher(KafkaConfig kafkaConfig, ILogger<TopicPublisher> logger, ISchemaRegistryClient schemaRegistryClient)
        {
            _kafkaConfig = kafkaConfig;
            _logger = logger;
            _schemaRegistryClient = schemaRegistryClient;


            //ProducerConfig is a configuration class for setting up a Kafka producer. It defines how the producer behaves, including Kafka broker settings, acknowledgments, and client identity.
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9093",//_kafkaConfig.BootstrapServers, /
                ClientId = "graphql-producer"

            };

            //A builder class that helps create a Kafka producer based on ProducerConfig.
            _producer = new ProducerBuilder<string, byte[]>(config)
            //This tells you:,how many messages have been sent,average message size,broker connection states,queue sizes,latency metrics, and more.
                .SetStatisticsHandler((_, json) =>
                    _logger.LogInformation($"Producer stats: {json}"))
                .Build();
            _schemaRegistryClient = schemaRegistryClient;
        }

        public async Task<bool> TryPublishMessage<TKey, TMessage>(TopicNameEnum topicName, TKey key, TMessage message)
        {
            try
            {
                Console.WriteLine($"🔹 Publishing Kafka Message - Topic: {topicName.GetEnumDescription()}, Key: {key}");
                // 1. Create an Avro serializer for the specific TMessage type
                var avroSerializer = new AvroSerializer<TMessage>(_schemaRegistryClient);

                // 2.Serialize the message into Avro(binary) format
                byte[] avroValue = await avroSerializer.SerializeAsync(
                    message,
                    new SerializationContext(MessageComponentType.Value, topicName.GetEnumDescription()));
     
                // 3. Create the message with the byte[] value
                var kafkaMessage = new Message<string, byte[]> 
                {
                    Key = key?.ToString() ?? string.Empty,
                    Value = avroValue
                };
                // Publish message to the Kafka topic
                //An asynchronous method that sends messages to a Kafka topic.
                var result = await _producer.ProduceAsync(topicName.GetEnumDescription(), kafkaMessage);

                _logger.LogInformation($"Message sent to {result.TopicPartitionOffset}: {message}");

                Console.WriteLine($"✅ Kafka Message Sent - Offset: {result.Offset}");

                return true;
            }
            catch (ProduceException<string, byte[]> ex)
            {
                _logger.LogError($"Kafka delivery error: {ex.Error.Reason}");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error while publishing message: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Properly disposes the Kafka producer when no longer needed.
        /// </summary>
        public void Dispose()
        {
            _producer.Flush(TimeSpan.FromSeconds(10)); // Ensures all messages are sent before closing the producer. Prevents message loss.
                        _producer.Dispose(); // Release Kafka producer resources
        }
    }
}

