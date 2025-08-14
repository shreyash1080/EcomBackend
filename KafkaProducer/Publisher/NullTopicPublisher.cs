using KafkaProducer.Topic; // Assuming TopicNameEnum is in this namespace

namespace KafkaProducer.Publisher
{
    /// <summary>
    /// A "Null Object" implementation of the publisher that does nothing.
    /// Used when Kafka is disabled to prevent the app from crashing.
    /// </summary>
    public class NullTopicPublisher : ITopicPublisher
    {
        public Task ProduceAsync<T>(string topic, T message)
        {
            // Log that publishing is skipped (optional, but helpful for debugging)
            Console.WriteLine($"[INFO] Kafka is disabled. Skipping publish to topic '{topic}'.");
            return Task.CompletedTask;
        }

        public Task<bool> TryPublishMessage<TKey, TMessage>(TopicNameEnum topicName, TKey key, TMessage message)
        {
            // Fulfill the contract by returning 'false' to indicate the message was not published.
            Console.WriteLine($"[INFO] Kafka is disabled. Skipping publish to topic '{topicName}'.");
            return Task.FromResult(false);
        }

        public void Dispose()
        {
            // This method is intentionally empty because there are no resources to dispose of.
        }
    }
}