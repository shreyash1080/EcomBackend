using Confluent.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafkaProducer.Configuration
{
    public class KafkaConfig
    {
        public string BootstrapServers { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string SchemaRegistryUrl { get; set; } = string.Empty;
        public ConsumerConfigSettings Consumer { get; set; } = new();
        public bool UseKafka { get; set; }
    }


    public class ConsumerConfigSettings
    {
        public string GroupId { get; set; } = "order-processor-group-v2";
        public string AutoOffsetReset { get; set; } = "Latest";

        public bool EnableAutoCommit { get; set; } = false;
    }
}
