using Application.Interfaces;
using Application.Interfaces.AdminDashboard;
using Application.Interfaces.EcomAdmin;
using Application.Interfaces.ECommerce;
using Application.Interfaces.ECommerce.Orders;
using Application.Interfaces.ECommerce.Reviews;
using Application.Interfaces.ECommerce.Users;
using Application.Service.UserService;
using Application.Services.AdminDashboard;
using Application.Services.ECommerce;
using Application.Services.ECommerce.Orders;
using Application.Services.ECommerce.Reviews;
using Application.Services.ECommerce.Users;
using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;


namespace Application
{
    public static class ApplicationRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            // --- 2. SERVICE REGISTRATIONS ---
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IEcomProductService, EcomProductService>();
            services.AddScoped<IEcomAdminService, EcomAdminService>();
            services.AddScoped<IUserServices, UserService>();
            services.AddScoped<IOrderServices, OrderServices>();
            services.AddScoped<IEcomUserServices, EcomUserService>();
            services.AddScoped<IEmailService, SendGridEmailService>();
            services.AddScoped<IReviewServices,ReviewServices>();    
            
            // --- 3. AUTOMAPPER ---
            // Ensure ProductMappingProfile exists in this assembly
            services.AddAutoMapper(typeof(ApplicationRegistration).Assembly);



            return services;
        }
    }
}