using API.BackgroundServices;
using API.GraphQl.AdminDashboard;
using API.GraphQl.AdminDashboard.Types.InputType;
using API.GraphQl.AdminDashboard.Types.OutputType;
using API.GraphQl.Ecommerce.Orders.Types;
using API.GraphQl.Ecommerce.Orders.Types.InputType;
using API.GraphQl.ECommerce;
using Application.AutoMapping;
using Application.AutoMapping.Ecommerce.Orders;
using Application.AutoMapping.Orders;
using Application.Services.AdminDashboard;
using Application.Services.ECommerce;
using Application.Services.ECommerce.Orders;
using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.AdminDashboard;
using Core.Interfaces.EcomAdmin;
using Core.Interfaces.Ecommerce;
using Core.Interfaces.Ecommerce.Orders;
using Infrastructure.Migrations;
using Infrastructure.Repositories.AdminDashboard;
using Infrastructure.Repositories.EcomAdminRepository;
using Infrastructure.Repositories.Ecommerce;
using Infrastructure.Repositories.Ecommerce.Orders;
using KafkaProducer.Avro.Generated;
using KafkaProducer.Configuration;
using KafkaProducer.Configuration;
using KafkaProducer.Consumer;
using KafkaProducer.Publisher;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Read the feature flag from appsettings.json
bool useKafka = builder.Configuration.GetValue<bool>("Kafka:UseKafka");
var _kafkaConfig = builder.Configuration.GetSection("Kafka").Get<KafkaConfig>();

// Register Hot Chocolate GraphQL Server
builder.Services.AddGraphQLServer()
    .AddAuthorization()
    .AddQueryType<Query>()
    .AddTypeExtension<QueryEcom>()
    .AddTypeExtension<QueryEcomAdmin>()
    .AddMutationType<Mutation>()
    .AddTypeExtension<OrderMutationsExtension>()
    //.AddTypeExtension<MutationEcom>()
    .AddType<AddProductInputType>()
    .AddType<ProductType>()
    .AddType<AddProductImageInputType>()
    .AddType<OrderInput>()
    .AddUploadType()
    .ModifyRequestOptions(o =>
    {
        o.ExecutionTimeout = TimeSpan.FromMinutes(3);
        o.IncludeExceptionDetails = true;
    });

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
string ecomAdminConnectionString = builder.Configuration.GetConnectionString("EcomAdminDbConnection");
string orderDbconnectionString = builder.Configuration.GetConnectionString("OrderDbconnection");


// Run DB Migrations
MigrationService.RunMigrations(connectionString);

builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(orderDbconnectionString)
);

// Register repositories
builder.Services.AddSingleton<IProductRepository>(provider => new ProductRepository(connectionString));
builder.Services.AddSingleton<IEcomProductRepository>(provider => new EComProductRepository(connectionString));
builder.Services.AddSingleton<IUserRepository>(provider => new UserRepository(connectionString));
builder.Services.AddSingleton<IEcomAdminRepository>(provider => new EcomAdminRepository(ecomAdminConnectionString));
builder.Services.AddScoped<IOrderRepository>(provider =>
{
    var dbContext = provider.GetRequiredService<OrdersDbContext>();
    return new EComOrderRepository( dbContext);
});



// Register services unconditionally, as they will always have their dependencies met.
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<EcomProductService>();
builder.Services.AddScoped<EcomAdminService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<OrderServices>();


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

// AutoMapper registration
builder.Services.AddAutoMapper(typeof(ProductMappingProfile));
builder.Services.AddAutoMapper(typeof(EcomProductMappingProfile));
builder.Services.AddAutoMapper(typeof(EcomAdminMappingProfile));
builder.Services.AddAutoMapper(typeof(OrdersMappingProfile));
builder.Services.AddAutoMapper(typeof(OrdersKafkaMappingProfile));



// Health checks for SQL Server and (conditionally) Kafka
var healthChecksBuilder = builder.Services.AddHealthChecks()
    .AddSqlServer(connectionString, timeout: TimeSpan.FromSeconds(5));

if (useKafka)
{
    healthChecksBuilder.AddKafka(new ProducerConfig
    {
        //Cloud Connect
        //BootstrapServers = builder.Configuration["Kafka:BootstrapServers"],
        //SecurityProtocol = SecurityProtocol.SaslSsl,
        //SaslMechanism = SaslMechanism.Plain,
        //SaslUsername = builder.Configuration["Kafka:SaslUsername"],
        //SaslPassword = builder.Configuration["Kafka:SaslPassword"],
        //SocketTimeoutMs = 5000,
        //MessageTimeoutMs = 5000,
        //RequestTimeoutMs = 5000
        // Connect to the local Kafka broker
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