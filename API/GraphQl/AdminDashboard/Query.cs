using Application.Interfaces.AdminDashboard;
using Application.Interfaces.ECommerce;
using Application.Interfaces.ECommerce.Orders;
using Application.Interfaces.ECommerce.Users;
using Application.Models.AdminDashboard;
using Application.Models.Ecommerce.Orders;
using Common.Response;
using Core.Interfaces.AdminDashboard;
using HotChocolate.Authorization;

namespace API.GraphQl.AdminDashboard 
{
    public class Query
    {

        [Authorize]
        [GraphQLName("GetProductsAsync")]
        public async Task<List<ProductModel>> GetProductsAsync(
              int UserId,
              [Service] IProductService productService) 
        {
            return await productService.GetProductsAsync(UserId);
        }

        [GraphQLName("GetAdminDashUserLoginAsync")]
        public async Task<string> GetAdminDashUserLoginAsync(
            string email,
            string password,
            [Service] IUserServices userService) 
        {
            return await userService.GetUserLoginServiceAsync(email, password,"Seller");
        }

        [GraphQLName("GetOrdersBySellerId")]
        public async Task<ServiceResponse<IEnumerable<OrderModel>>> GetOrdersBySellerId(
          int sellerId,
          [Service] IOrderServices service){

           return await service.GetOrdersBySeller(sellerId);
        }


        [GraphQLName("GetDashboardLayoutAsync")]
        public async Task<ServiceResponse<List<DashboardWidgetModel>>> GetDashboardLayoutAsync([Service] IProductService dashboardService)
        {
            return await dashboardService.GetDashboardLayoutServiceAsync();
        }
    }
}
