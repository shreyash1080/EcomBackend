using API.BackgroundServices;
using API.GraphQl.AdminDashboard;
using API.GraphQl.AdminDashboard.Types.InputType;
using API.GraphQl.AdminDashboard.Types.OutputType;
using API.GraphQl.Ecommerce.Orders.Types;
using API.GraphQl.Ecommerce.Orders.Types.InputType;
using API.GraphQl.Ecommerce.Types;
using API.GraphQl.Ecommerce.Types.Input;
using API.GraphQl.ECommerce;
using Application.AutoMapping;
using Application.AutoMapping.Ecommerce.Orders;
using Application.AutoMapping.Ecommerce.Users;
using Application.AutoMapping.Orders;
using Application.Service.UserService;
using Application.Services.AdminDashboard;
using Application.Services.ECommerce;
using Application.Services.ECommerce.Orders;
using Application.Services.ECommerce.Users;
using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Core.Entities.Ecommerce.data;
using Core.Entities.Ecommerce.Data;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces;
using Core.Interfaces.AdminDashboard;
using Core.Interfaces.EcomAdmin;
using Core.Interfaces.Ecommerce;
using Core.Interfaces.Ecommerce.Orders;
using Infrastructure.Migrations;
using Infrastructure.Repositories;
using Infrastructure.Repositories.AdminDashboard;
using Infrastructure.Repositories.EcomAdmin;
using Infrastructure.Repositories.Ecommerce;
using Infrastructure.Repositories.Ecommerce.Orders;
using Infrastructure.Repositories.Ecommerce.Users;
using KafkaProducer.Configuration;
using KafkaProducer.Consumer;
using KafkaProducer.Publisher;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Win32;
using System.Text;
using API.GraphQl;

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