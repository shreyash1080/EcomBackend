using KafkaProducer.Topic;
using System;

namespace Outbox.Worker.Helpers
{
    public static class TopicResolver
    {

        // Convert the DB topic string into our TopicNameEnum.
     
        public static TopicNameEnum Resolve(string topic)
        {
            foreach (TopicNameEnum enumValue in Enum.GetValues(typeof(TopicNameEnum)))
            {
                string desc = enumValue.GetEnumDescription();

                if (string.Equals(desc, topic, StringComparison.OrdinalIgnoreCase))
                    return enumValue;
            }

            throw new Exception($"Unknown Kafka topic: {topic}");
        }
    }
}
