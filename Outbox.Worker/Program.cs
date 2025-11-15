using Confluent.SchemaRegistry;
using KafkaProducer.Configuration;
using KafkaProducer.Publisher;
using Microsoft.Extensions.Options;
using Outbox.Worker;
using Outbox.Worker.Config;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Services.Configure<KafkaConfig>(
    builder.Configuration.GetSection("Kafka")
);

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<KafkaConfig>>().Value
);


builder.Services.AddSingleton<ISchemaRegistryClient>(sp =>
{
    var kafkaConfig = sp.GetRequiredService<KafkaConfig>();

    var config = new SchemaRegistryConfig
    {
        Url = kafkaConfig.SchemaRegistryUrl,
    };
    return new CachedSchemaRegistryClient(config);
});

builder.Services.AddSingleton<ITopicPublisher, TopicPublisher>();
builder.Services.AddHostedService<OutboxPublisherWorker>();

// Bind Outbox settings section
builder.Services.Configure<OutboxSettings>(
    builder.Configuration.GetSection("Outbox")
);

var host = builder.Build();
await host.RunAsync();
