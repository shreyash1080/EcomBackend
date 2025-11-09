using Application.AutoMapping;
using Application.Interfaces.AdminDashboard;
using Application.Interfaces.EcomAdmin;
using Application.Interfaces.ECommerce;
using Application.Interfaces.ECommerce.Orders;
using Application.Interfaces.ECommerce.Users;
using Application.Service.UserService;
using Application.Services.AdminDashboard;
using Application.Services.ECommerce;
using Application.Services.ECommerce.Orders;
using Application.Services.ECommerce.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class ApplicationRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Service registrations
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IEcomProductService, EcomProductService>();
            services.AddScoped<IEcomAdminService, EcomAdminService>();
            services.AddScoped<IUserServices, UserService>();
            services.AddScoped<IOrderServices, OrderServices>();
            services.AddScoped<IEcomUserServices, EcomUserService>();

            // AutoMapper auto-discovery
            services.AddAutoMapper(typeof(ProductMappingProfile).Assembly);

            return services;
        }
    }
}
