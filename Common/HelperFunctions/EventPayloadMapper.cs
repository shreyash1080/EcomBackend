using Newtonsoft.Json;
using KafkaProducer.Avro.Generated;

namespace Outbox.Worker.Helpers
{
    public static class EventPayloadMapper
    {
        public static object MapPayload(string eventType, string payloadJson)
        {
            switch (eventType)
            {
                case "OrderCreated":
                    var order = JsonConvert.DeserializeObject<OrderEvent>(payloadJson);
                    order.Items = order.Items?.ToList() ?? new List<OrderItemDetail>();
                    return order;

                //case "PaymentConfirmed":
                //    return JsonConvert.DeserializeObject<PaymentEvent>(payloadJson);

                //case "InventoryReduced":
                //    return JsonConvert.DeserializeObject<StockEvent>(payloadJson);

                default:
                    throw new Exception($"No Avro model mapping for EventType={eventType}");
            }
        }
    }
}
