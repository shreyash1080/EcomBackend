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
using Application.Services.AdminDashboard;
using KafkaProducer.Topic;
using System.Threading.Tasks; // <-- add this

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        try
        {
            // Part 1: Configure ASP.NET Core's FormOptions to handle large files
            builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
            {
                // The default is 128 MB, which is usually fine.
                // You can increase it if you need to handle larger files.
                options.MultipartBodyLengthLimit = 200 * 1024 * 1024; // e.g., 200 MB
            });

            // Your existing service registrations
            builder.Services.AddGraphQLServer()
        .AddAuthorization()
        .AddQueryType<Query>()
        .AddMutationType<Mutation>()
        .AddType<AddProductInputType>()
        .AddType<UpdateProductInputType>() // It's good practice to register all your types
        .AddType<ProductType>()
        // .AllowIntrospection(true) is obsolete. Introspection is on by default in dev.
        // To disable for production, you would call .DisableIntrospection()
        .ModifyRequestOptions(o =>
        {
            o.ExecutionTimeout = TimeSpan.FromMinutes(60);
            // Only include full exception details when in development for security
            o.IncludeExceptionDetails = builder.Environment.IsDevelopment();
        })
    // This is the correct method for file uploads in modern HotChocolate
    .AddUploadType(); // <--- THIS IS THE KEY v15+ METHOD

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
                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context => Task.CompletedTask
                    };
                });

            string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            MigrationService.RunMigrations(connectionString);

            builder.Services.AddSingleton<IProductRepository>(_ => new ProductRepository(connectionString));
            builder.Services.AddSingleton<IUserRepository>(_ => new UserRepository(connectionString));
            builder.Services.AddScoped<ProductService>();
            builder.Services.AddScoped<UserService>();

            builder.Services.Configure<KafkaConfig>(builder.Configuration.GetSection("Kafka"));
            builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<KafkaConfig>>().Value);

            bool kafkaEnabled = false;
            if (kafkaEnabled)
            {
                builder.Services.AddSingleton<ITopicPublisher, TopicPublisher>();
            }
            else
            {
                builder.Services.AddSingleton<ITopicPublisher, NoOpTopicPublisher>();
            }

            builder.Services.AddAutoMapper(typeof(ProductMappingProfile));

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

            //builder.Services.AddHealthChecks();
            //app.MapHealthChecks("/health");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseCors("AllowAll");
            app.UseRouting();

            app.MapGraphQL();

            await app.RunAsync(); // <-- await here to catch async exceptions properly
        }
        catch (Exception ex)
        {
            // Add detailed logging
            Console.WriteLine($"Fatal error: {ex}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");

            // Log inner exceptions
            var inner = ex.InnerException;
            while (inner != null)
            {
                Console.WriteLine($"Inner exception: {inner.Message}");
                Console.WriteLine($"Inner stack trace: {inner.StackTrace}");
                inner = inner.InnerException;
            }

            throw;
        }
    }
}

// No-op Kafka publisher
public class NoOpTopicPublisher : ITopicPublisher, IDisposable
{
    public void Dispose() { }
    public Task PublishAsync<T>(string topic, T message) => Task.CompletedTask;
    public Task<bool> TryPublishMessage<TKey, TMessage>(TopicNameEnum topicName, TKey key, TMessage message) =>
        Task.FromResult(true);
}
