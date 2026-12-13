using Core.Entities.Ecommerce.data;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces;
using Core.Interfaces.AdminDashboard;
using Core.Interfaces.EcomAdmin;
using Core.Interfaces.Ecommerce;
using Core.Interfaces.Ecommerce.Orders;
using Core.Interfaces.Ecommerce.Users;
using Core.Interfaces.ECommerce.InventoryService;
using Infrastructure.Migrations;
using Infrastructure.Repositories;
using Infrastructure.Repositories.AdminDashboard;
using Infrastructure.Repositories.EcomAdmin;
using Infrastructure.Repositories.Ecommerce;
using Infrastructure.Repositories.Ecommerce.Orders;
using Infrastructure.Repositories.Ecommerce.Reviews;
using Infrastructure.Repositories.Ecommerce.Users;
using Infrastructure.Service.InventoryLockService;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RedLockNet;
using RedLockNet.SERedis;
using RedLockNet.SERedis.Configuration;
using StackExchange.Redis;
using System.Net;
using Microsoft.Data.SqlClient;

namespace Infrastructure
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            string defaultConn = configuration.GetConnectionString("DefaultConnection")!;
            string orderConn = configuration.GetConnectionString("OrderDbconnection")!;
            string userConn = configuration.GetConnectionString("EcomUserDbConnection")!;
            string ecomAdminConn = configuration.GetConnectionString("EcomAdminDbConnection")!;
            var builder = new SqlConnectionStringBuilder(defaultConn);

            Console.WriteLine($"SQL Server: {builder.DataSource}");
            Console.WriteLine($"Database: {builder.InitialCatalog}");
            Console.WriteLine($"Authentication: {builder.UserID}");
            services.AddDbContext<OrdersContext>(options => options.UseSqlServer(orderConn));
            services.AddDbContext<UsersContext>(options => options.UseSqlServer(userConn));
            services.AddDbContext<ApplicationDbContext>(options =>options.UseSqlServer(ecomAdminConn));

            services.AddScoped<IProductRepository>(provider => new ProductRepository(defaultConn));
            services.AddScoped<IEcomProductRepository>(provider => new EComProductRepository(defaultConn));
            services.AddScoped<IEcomAdminRepository>(provider => new EcomAdminRepository(ecomAdminConn));
            services.AddScoped<IOrderRepository, EComOrderRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEcomUserRepository, EcomUserRepository>();
            services.AddScoped<IReviewRepository, EComReviewRepository>();
            services.AddScoped<IDashboardRepository, DashboardRepository>();

            var redisSection = configuration.GetSection("RedisSettings");
            var redisUrl = redisSection.GetValue<string>("Url") ?? "localhost:6379";


            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisUrl;
                options.InstanceName = "EcomDashboard_"; // Optional prefix
            });
            var configOptions = ConfigurationOptions.Parse(redisUrl);
            configOptions.AbortOnConnectFail = false;
            services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect(configOptions));

            var endPoints = new List<RedLockEndPoint>
            {
                new DnsEndPoint(redisUrl.Split(':')[0], int.Parse(redisUrl.Split(':')[1]))
            };
            services.AddSingleton<IDistributedLockFactory>(sp => RedLockFactory.Create(endPoints));

            services.AddSingleton<IInventoryLockService, InventoryLockService>();

            var sqlBuilder = new SqlConnectionStringBuilder(defaultConn)
            {
                Encrypt = false,
            };


            Console.WriteLine($"FM Server: {sqlBuilder.DataSource}");
            Console.WriteLine($"FM Database: {sqlBuilder.InitialCatalog}");
            Console.WriteLine($"FM Encrypt: {sqlBuilder.Encrypt}");
            Console.WriteLine($"FM TrustServerCertificate: {sqlBuilder.TrustServerCertificate}");

            Console.WriteLine("SQL connection successful!");
            MigrationService.RunMigrations(defaultConn);

            return services;
        }
    }
}
