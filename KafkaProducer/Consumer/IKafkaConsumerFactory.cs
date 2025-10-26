using Confluent.Kafka;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafkaProducer.Consumer
{
    public interface IKafkaConsumerFactory<TKey, TValue>
    {
        IConsumer<TKey, TValue> CreateConsumer();
    }
}
