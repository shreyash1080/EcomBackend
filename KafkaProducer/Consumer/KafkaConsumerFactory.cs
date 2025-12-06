using Confluent.Kafka;
using Confluent.Kafka.SyncOverAsync;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using KafkaProducer.Avro.Generated;
using KafkaProducer.Configuration;
using Newtonsoft.Json;

namespace KafkaProducer.Consumer
{
    public class KafkaConsumerFactory : IKafkaConsumerFactory
    {
        private readonly KafkaConfig _config;
        private readonly ISchemaRegistryClient _schemaRegistryClient;
        public KafkaConsumerFactory(KafkaConfig config, ISchemaRegistryClient schemaRegistryClient)
        {
            _config = config;
            _schemaRegistryClient = schemaRegistryClient;
        }

        public ConsumerBuilder<TKey, TValue> CreateBuilder<TKey, TValue>()
              where TValue : class
        {
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = "localhost:9093",
                GroupId = _config.Consumer.GroupId,
                AutoOffsetReset = AutoOffsetReset.Latest,//Latest caused order consumer
                EnableAutoCommit = !_config.Consumer.EnableAutoCommit,
                SessionTimeoutMs = 30000,
                AllowAutoCreateTopics = false
            };

            var builder = new ConsumerBuilder<TKey, TValue>(consumerConfig);

            // --- Configure Key Deserializer ---
            // Handle common key types automatically
            if (typeof(TKey) == typeof(string))
            {
                builder.SetKeyDeserializer((IDeserializer<TKey>)Deserializers.Utf8);
            }
            else if (typeof(TKey) == typeof(Ignore) || typeof(TKey) == typeof(Null))
            {
                // Use a cast to ensure type compatibility
                builder.SetKeyDeserializer((IDeserializer<TKey>)Deserializers.Ignore);
            }
            else
            {
                // Default to Avro for any other complex type
                builder.SetKeyDeserializer(new AvroDeserializer<TKey>(_schemaRegistryClient).AsSyncOverAsync());
            }

            //Assumes the value is always Avro.
           // Uses the Schema Registry to validate and deserialize messages into your class
            builder.SetValueDeserializer(new AvroDeserializer<TValue>(_schemaRegistryClient).AsSyncOverAsync());

            return builder;
        }
    }
}
