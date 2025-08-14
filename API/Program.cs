using Application.AutoMapping;
using Infrastructure.Migrations;
using Infrastructure.Repositories;
using KafkaProducer.Configuration;
using KafkaProducer.Publisher;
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
using Application.Services.AdminDashboard; // Add this using directive

var builder = WebApplication.CreateBuilder(args);

// Register Hot Chocolate GraphQL Server
builder.Services.AddGraphQLServer()
    .AddAuthorization() // Enable authorization
    .AddQueryType<Query>() // Root Query
    .AddMutationType<Mutation>() // Root Mutation
    .AddType<AddProductInputType>() // Register Input types
    .AddType<ProductType>() // Register Output types
    .AddType<AddProductImageInputType>()
     .AddUploadType()
    .AllowIntrospection(true).ModifyOptions(options => options.StrictValidation = false) // Allows extra fields (for flexibility)
    .ModifyRequestOptions(o =>
    {
        o.ExecutionTimeout = TimeSpan.FromMinutes(3); // Increase execution timeout for long queries/mutations
        o.IncludeExceptionDetails = true; // Helpful for debugging; disable in prod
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
            ClockSkew = TimeSpan.Zero // No clock skew to enforce strict expiry
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                // Optionally log or handle failed authentication here
                return Task.CompletedTask;
            }
        };
    });

// Connection string from appsettings.json
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Run DB Migrations before adding services dependent on DB
MigrationService.RunMigrations(connectionString);

// Register repositories as singletons since they hold DB connection strings only
builder.Services.AddSingleton<IProductRepository>(provider =>
    new ProductRepository(connectionString));

builder.Services.AddSingleton<IUserRepository>(provider =>
    new UserRepository(connectionString));

// Register services as scoped (per request)
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<UserService>();

// Kafka config registration
builder.Services.Configure<KafkaConfig>(builder.Configuration.GetSection("Kafka"));
builder.Services.AddSingleton<KafkaConfig>(sp =>
    sp.GetRequiredService<IOptions<KafkaConfig>>().Value);

// Kafka Producer singleton registration
builder.Services.AddSingleton<ITopicPublisher, TopicPublisher>();

// AutoMapper registration with mapping profile type
builder.Services.AddAutoMapper(typeof(ProductMappingProfile));

// Health checks for SQL Server and Kafka
builder.Services.AddHealthChecks()
    .AddSqlServer(connectionString, timeout: TimeSpan.FromSeconds(5))
    .AddKafka(new ProducerConfig
    {
        BootstrapServers = builder.Configuration["Kafka:BootstrapServers"],
        SecurityProtocol = SecurityProtocol.SaslSsl,
        SaslMechanism = SaslMechanism.Plain,
        SaslUsername = builder.Configuration["Kafka:SaslUsername"],
        SaslPassword = builder.Configuration["Kafka:SaslPassword"],
        SocketTimeoutMs = 5000,
        MessageTimeoutMs = 5000,
        RequestTimeoutMs = 5000
    }, timeout: TimeSpan.FromSeconds(10));

// CORS policy - allow all origins, headers, and methods (for dev/testing)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Use Routing first
app.UseRouting();

// Then, apply the CORS policy. This is critical for preflight requests.
app.UseCors("http://localhost:3000/");

// Now, handle Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map your endpoints last
app.MapHealthChecks("/health");
app.MapGraphQL();

// Optional: HTTPS redirection
app.UseHttpsRedirection();

app.Run();

