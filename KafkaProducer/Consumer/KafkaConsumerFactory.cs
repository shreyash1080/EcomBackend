using Confluent.Kafka;
using KafkaProducer.Configuration;
using KafkaProducer.Avro.Generated;
using Newtonsoft.Json;

namespace KafkaProducer.Consumer
{
    public class KafkaConsumerFactory : IKafkaConsumerFactory<string, OrderEvent>
    {
        private readonly KafkaConfig _config;

        public KafkaConsumerFactory(KafkaConfig config)
        {
            _config = config;
        }

        public IConsumer<string, OrderEvent> CreateConsumer()
        {
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = "localhost:9093",
                GroupId = _config.Consumer.GroupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = _config.Consumer.EnableAutoCommit,
                SessionTimeoutMs = 30000,
                AllowAutoCreateTopics = false
            };

            var consumerBuilder = new ConsumerBuilder<string, OrderEvent>(consumerConfig)
                .SetKeyDeserializer(Deserializers.Utf8)            // Key = string
                .SetValueDeserializer(new JsonDeserializer<OrderEvent>()); // Value = JSON

            return consumerBuilder.Build();
        }
    }

    public class JsonDeserializer<T> : IDeserializer<T>
    {
        public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            if (isNull || data.IsEmpty) return default!;
            var json = System.Text.Encoding.UTF8.GetString(data);
            return JsonConvert.DeserializeObject<T>(json) ?? default!;
        }
    }
}
