using Confluent.Kafka;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafkaProducer.Consumer
{
    public interface IKafkaConsumerFactory
    {
        //Confluent.Kafka class used to configure and build a Kafka consumer.
        ConsumerBuilder<TKey, TValue> CreateBuilder<TKey, TValue>()
             where TValue : class;
    }
}
