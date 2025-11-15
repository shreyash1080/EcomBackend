using Dapper;
using KafkaProducer.Publisher;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Outbox.Worker.Config;
using Outbox.Worker.Helpers;

namespace Outbox.Worker
{
    public class OutboxPublisherWorker : BackgroundService
    {
        private readonly ILogger<OutboxPublisherWorker> _logger;
        private readonly OutboxSettings _settings;
        private readonly string _connectionString;
        private readonly ITopicPublisher _topicPublisher;

        public OutboxPublisherWorker(
            ILogger<OutboxPublisherWorker> logger,
            IOptions<OutboxSettings> settings,
            IConfiguration config,
            ITopicPublisher topicPublisher)
        {
            _logger = logger;
            _settings = settings.Value;
            _connectionString = config.GetConnectionString("OrderDbconnection")
                ?? throw new Exception("OrderDbconnection is missing in configuration.");

            _topicPublisher = topicPublisher
                ?? throw new ArgumentNullException(nameof(topicPublisher));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Outbox Worker started.");

            while (!stoppingToken.IsCancellationRequested)
            {

                try
                {
                    await ProcessPendingEventsAsync(stoppingToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Worker encountered an error.");
                }

                await Task.Delay(
                    TimeSpan.FromSeconds(_settings.PollIntervalSeconds),
                    stoppingToken
                ).ConfigureAwait(false);
            }

            _logger.LogInformation("Outbox Worker stopping...");
        }

        public override Task StopAsync(CancellationToken token)
        {
            _logger.LogInformation("Outbox Worker stopped.");
            return base.StopAsync(token);
        }

        private async Task ProcessPendingEventsAsync(CancellationToken ct)
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct).ConfigureAwait(false);

            var events = await conn.QueryAsync<OutboxEventRow>(@"
                SELECT TOP (@BatchSize) *
                FROM Outbox.OutboxEvents
                WHERE Status = 0 AND Retries < @MaxRetries
                ORDER BY CreatedAt",
                new { BatchSize = _settings.BatchSize, MaxRetries = _settings.MaxRetries }
            ).ConfigureAwait(false);

            foreach (var evt in events)
            {
                if (ct.IsCancellationRequested)
                    return;

                try
                {
                    var topicEnum = TopicResolver.Resolve(evt.Topic);

                    var messageValue = EventPayloadMapper.MapPayload(evt.EventType, evt.Payload);

                    var key = evt.AggregateId;

                    bool published = await _topicPublisher
                        .TryPublishMessage(topicEnum, key, messageValue)
                        .ConfigureAwait(false);

                    if (published)
                    {
                        await conn.ExecuteAsync(@"
                            UPDATE Outbox.OutboxEvents
                            SET Status = 1, SentAt = SYSUTCDATETIME()
                            WHERE Id = @Id",
                            new { evt.Id }
                        ).ConfigureAwait(false);

                        _logger.LogInformation($"✔ Event {evt.Id} published to Kafka.");
                    }
                    else
                    {
                        await HandleRetryAsync(conn, evt);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to publish event {evt.Id}");

                    await conn.ExecuteAsync(@"
                        UPDATE Outbox.OutboxEvents
                        SET Retries = Retries + 1
                        WHERE Id = @Id",
                        new { evt.Id }
                    ).ConfigureAwait(false);
                }
            }
        }

        private async Task HandleRetryAsync(SqlConnection conn, OutboxEventRow evt)
        {
            if (evt.Retries + 1 >= _settings.MaxRetries)
            {
                await conn.ExecuteAsync(@"
                    UPDATE Outbox.OutboxEvents
                    SET Status = 2, SentAt = SYSUTCDATETIME()
                    WHERE Id = @Id",
                    new { evt.Id }
                ).ConfigureAwait(false);

                _logger.LogError($"❌ Event {evt.Id} moved to DEAD LETTER.");
                return;
            }

            await conn.ExecuteAsync(@"
                UPDATE Outbox.OutboxEvents
                SET Retries = Retries + 1
                WHERE Id = @Id",
                new { evt.Id }
            ).ConfigureAwait(false);

            _logger.LogWarning($"⚠ Retry increased for event {evt.Id}. (Retry #{evt.Retries + 1})");
        }
    }
}
