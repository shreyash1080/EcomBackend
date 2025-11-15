using Confluent.SchemaRegistry;
using KafkaProducer.Configuration;
using KafkaProducer.Publisher;
using Confluent.SchemaRegistry;
using Microsoft.Extensions.Options;
using Outbox.Worker;
using Outbox.Worker.Config;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// --------------------------------------------------
// 1. Load configuration (appsettings.json)
// --------------------------------------------------
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// --------------------------------------------------
// 2. Register KafkaConfig (REQUIRED)
// --------------------------------------------------
builder.Services.Configure<KafkaConfig>(
    builder.Configuration.GetSection("Kafka")
);

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<KafkaConfig>>().Value
);


builder.Services.AddSingleton<ISchemaRegistryClient>(sp =>
{
    var config = new SchemaRegistryConfig
    {
        Url = "http://localhost:8081"
    };
    return new CachedSchemaRegistryClient(config);
});

builder.Services.AddSingleton<ITopicPublisher, TopicPublisher>();
builder.Services.AddHostedService<OutboxPublisherWorker>();



// --------------------------------------------------
// 4. Bind Outbox settings section
// --------------------------------------------------
builder.Services.Configure<OutboxSettings>(
    builder.Configuration.GetSection("Outbox")
);

// --------------------------------------------------
// 5. Register Worker
// --------------------------------------------------

// --------------------------------------------------
// 6. Build host and run
// --------------------------------------------------
var host = builder.Build();
await host.RunAsync();
