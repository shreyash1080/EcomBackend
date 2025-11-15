namespace Outbox.Worker.Config
{
    public class OutboxEventRow
    {
        public int Id { get; set; }
        public required string Payload { get; set; }
        public required string EventType { get; set; }
        public required string Topic { get; set; }
        public int AggregateId { get; set; }
        public int Retries { get; set; }
    }

}