using Core.Entities.Ecommerce.data;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces;
using Core.Interfaces.AdminDashboard;
using Core.Interfaces.EcomAdmin;
using Core.Interfaces.Ecommerce;
using Core.Interfaces.Ecommerce.Orders;
using Core.Interfaces.Ecommerce.Users;
using Infrastructure.Migrations;
using Infrastructure.Repositories;
using Infrastructure.Repositories.AdminDashboard;
using Infrastructure.Repositories.EcomAdmin;
using Infrastructure.Repositories.Ecommerce;
using Infrastructure.Repositories.Ecommerce.Orders;
using Infrastructure.Repositories.Ecommerce.Users;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Infrastructure
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            string defaultConn = configuration.GetConnectionString("DefaultConnection")!;
            string ecomAdminConn = configuration.GetConnectionString("EcomAdminDbConnection")!;
            string orderConn = configuration.GetConnectionString("OrderDbconnection")!;
            string userConn = configuration.GetConnectionString("EcomUserDbConnection")!;

            // DbContexts
            services.AddDbContext<OrdersDbContext>(options => options.UseSqlServer(orderConn));
            services.AddDbContext<UsersContext>(options => options.UseSqlServer(userConn));

            // String-based repositories
            services.AddSingleton<IProductRepository>(provider => new ProductRepository(defaultConn));
            services.AddSingleton<IEcomProductRepository>(provider => new EComProductRepository(defaultConn));
            services.AddSingleton<IEcomAdminRepository>(provider => new EcomAdminRepository(ecomAdminConn));


            services.AddScoped<IOrderRepository, EComOrderRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEcomUserRepository, EcomUserRepository>();

            // Migrations
            MigrationService.RunMigrations(defaultConn);

            return services;
        }
    }
}
