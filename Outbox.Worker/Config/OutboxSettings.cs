namespace Outbox.Worker.Config
{
    public class OutboxSettings
    {
        public int PollIntervalSeconds { get; set; }
        public int BatchSize { get; set; }
        public int MaxRetries { get; set; }
    }
}
