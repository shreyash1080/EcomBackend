using API.BackgroundServices;
using Confluent.Kafka;
using Confluent.SchemaRegistry;
using KafkaProducer.Configuration;
using KafkaProducer.Consumer;
using KafkaProducer.Publisher;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using API.GraphQl;
using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Read the feature flag from appsettings.json
bool useKafka = builder.Configuration.GetValue<bool>("Kafka:UseKafka");
var _kafkaConfig = builder.Configuration.GetSection("Kafka").Get<KafkaConfig>();

builder.Services.AddGraphQlServices();
// Configure JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
            ClockSkew = TimeSpan.Zero
        };
    });

// Connection string from appsettings.json
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// === Register all your dependencies in two clean lines ===
//Application and Infrastructure layers dependency injection
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

if (useKafka)
{
    // If Kafka is ON, register the real services.
    Console.WriteLine("✅ Kafka is enabled. Registering Kafka services...");
    builder.Services.Configure<KafkaConfig>(builder.Configuration.GetSection("Kafka"));
    builder.Services.AddSingleton<KafkaConfig>(sp =>
        sp.GetRequiredService<IOptions<KafkaConfig>>().Value);
    builder.Services.AddSingleton<ITopicPublisher, TopicPublisher>();

    builder.Services.AddSingleton<ISchemaRegistryClient>(sp =>
    {
        var config = sp.GetRequiredService<KafkaConfig>();
        //This class holds connection settings for the Schema Registry.
        var schemaRegistryConfig = new Confluent.SchemaRegistry.SchemaRegistryConfig
        {
            Url = config.SchemaRegistryUrl,

        };
        //Why Cache? -  Because it avoids repeatedly calling the Schema Registry for every message.
        //Once it retrieves a schema, it keeps it in memory for fast reuse.
        return new CachedSchemaRegistryClient(schemaRegistryConfig);

    });
    builder.Services.AddSingleton<IKafkaConsumerFactory, KafkaConsumerFactory>();
    builder.Services.AddHostedService<OrderConsumerService>();
}
else
{
    // If Kafka is OFF, register the safe, dummy publisher.
    Console.WriteLine("ℹ️ Kafka is disabled. Registering NullTopicPublisher.");
    builder.Services.AddSingleton<ITopicPublisher, NullTopicPublisher>();
}

// Health checks for SQL Server and (conditionally) Kafka
var healthChecksBuilder = builder.Services.AddHealthChecks()
    .AddSqlServer(connectionString, timeout: TimeSpan.FromSeconds(5));

if (useKafka)
{
    healthChecksBuilder.AddKafka(new ProducerConfig
    {
        BootstrapServers = _kafkaConfig.BootstrapServers, // This will get "localhost:9093" from your appsettings
        ClientId = "graphql-producer"
    }, timeout: TimeSpan.FromSeconds(10));
}

// CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowAll",
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:3000", "https://devdior.netlify.app", "https://bigbazzar.netlify.app", "http://localhost:3001")
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .AllowCredentials();
                      });
});

var app = builder.Build();

app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapGraphQL();
app.Run();