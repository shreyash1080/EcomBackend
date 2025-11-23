using Infrastructure.Service.InventoryLockService;
using Application.Services.Background;
using Confluent.SchemaRegistry;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.ECommerce.InventoryService;
using Core.Interfaces.Ecommerce.Orders;
using Infrastructure.Repositories.Ecommerce.Orders;
using KafkaProducer.Configuration;
using KafkaProducer.Consumer.Services;
using KafkaProducer.Publisher;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Outbox.Worker;
using Outbox.Worker.Config;
using StackExchange.Redis;
using RedLockNet;
using RedLockNet.SERedis;
using RedLockNet.SERedis.Configuration;
using System.Net;
using KafkaProducer.Consumer;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// 1. Load Config
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// --- KAFKA CONFIG ---
builder.Services.Configure<KafkaConfig>(builder.Configuration.GetSection("Kafka"));
builder.Services.Configure<OutboxSettings>(builder.Configuration.GetSection("Outbox"));

builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<KafkaConfig>>().Value);

builder.Services.AddSingleton<ISchemaRegistryClient>(sp =>
{
    var kafkaConfig = sp.GetRequiredService<KafkaConfig>();
    var config = new SchemaRegistryConfig { Url = kafkaConfig.SchemaRegistryUrl };
    return new CachedSchemaRegistryClient(config);
});

builder.Services.AddSingleton<IKafkaConsumerFactory, KafkaConsumerFactory>();
builder.Services.AddSingleton<ITopicPublisher, TopicPublisher>();

// --- REDIS & REDLOCK SETUP (The Fix) ---
var redisSection = builder.Configuration.GetSection("RedisSettings");
var redisUrl = redisSection.GetValue<string>("Url") ?? "localhost:6379";

// A. Register Redis Connection
var configOptions = ConfigurationOptions.Parse(redisUrl);
configOptions.AbortOnConnectFail = false;
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(configOptions));

// B. Register RedLock Factory (THIS WAS MISSING)
var endPoints = new List<RedLockEndPoint>
{
    new DnsEndPoint(redisUrl.Split(':')[0], int.Parse(redisUrl.Split(':')[1]))
};
builder.Services.AddSingleton<IDistributedLockFactory>(sp => RedLockFactory.Create(endPoints));

// C. Register Inventory Lock Service
builder.Services.AddSingleton<IInventoryLockService, InventoryLockService>();

// --- DATABASE SETUP ---
var orderConn = builder.Configuration.GetConnectionString("OrderDbconnection");
var defaultConn = builder.Configuration.GetConnectionString("DefaultConnection"); 

// Register Context
builder.Services.AddDbContext<OrdersContext>(options =>
    options.UseSqlServer(orderConn));

// Register Repository (Injects DefaultConnection manually via Configuration)
builder.Services.AddScoped<IOrderRepository, EComOrderRepository>();

// --- HOSTED SERVICES ---
// 1. The Outbox Publisher
builder.Services.AddHostedService<OutboxPublisherWorker>();

// 2. The Janitor (Cleanup)
builder.Services.AddHostedService<OrderCleanupService>();

// 3. The Inventory Sync (Consumer)
builder.Services.AddHostedService<OrderConsumerService>();

var host = builder.Build();
await host.RunAsync();