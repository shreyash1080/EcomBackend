using Application.AutoMapping;
using Infrastructure.Migrations;
using Infrastructure.Repositories;
using KafkaProducer.Configuration;
using KafkaProducer.Publisher; // <-- ADD THIS USING STATEMENT
using Microsoft.Extensions.Options;
using Confluent.Kafka;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using API.GraphQl.AdminDashboard;
using API.GraphQl.AdminDashboard.Types.InputType;
using API.GraphQl.AdminDashboard.Types.OutputType;
using Core.Interfaces.AdminDashboard;
using Infrastructure.Repositories.AdminDashboard;
using Application.Services.AdminDashboard;
using API.GraphQl.ECommerce;
using Infrastructure.Repositories.Ecommerce;
using Application.Services.ECommerce;
using Core.Interfaces.Ecommerce;

var builder = WebApplication.CreateBuilder(args);

// Read the feature flag from appsettings.json
bool useKafka = builder.Configuration.GetValue<bool>("Kafka:UseKafka");
var _kafkaConfig = builder.Configuration.GetSection("Kafka").Get<KafkaConfig>();

// Register Hot Chocolate GraphQL Server
builder.Services.AddGraphQLServer()
    .AddAuthorization()
    .AddQueryType<Query>()
    .AddTypeExtension<QueryEcom>()
    .AddMutationType<Mutation>()
    //.AddTypeExtension<MutationEcom>()
    .AddType<AddProductInputType>()
    .AddType<ProductType>()
    .AddType<AddProductImageInputType>()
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

// Run DB Migrations
MigrationService.RunMigrations(connectionString);

// Register repositories
builder.Services.AddSingleton<IProductRepository>(provider => new ProductRepository(connectionString));
builder.Services.AddSingleton<IEcomProductRepository>(provider => new EComProductRepository(connectionString));
builder.Services.AddSingleton<IUserRepository>(provider => new UserRepository(connectionString));

// Register services unconditionally, as they will always have their dependencies met.
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<EcomProductService>();
builder.Services.AddScoped<UserService>();

// --- THIS IS THE MODIFIED LOGIC ---
if (useKafka)
{
    // If Kafka is ON, register the real services.
    Console.WriteLine("✅ Kafka is enabled. Registering Kafka services...");
    builder.Services.Configure<KafkaConfig>(builder.Configuration.GetSection("Kafka"));
    builder.Services.AddSingleton<KafkaConfig>(sp =>
        sp.GetRequiredService<IOptions<KafkaConfig>>().Value);
    builder.Services.AddSingleton<ITopicPublisher, TopicPublisher>();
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