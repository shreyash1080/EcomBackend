using Application.Interfaces.AdminDashboard;
using Application.Interfaces.ECommerce.Users;
using Application.Models.AdminDashboard;
using HotChocolate.Authorization;

namespace API.GraphQl.AdminDashboard 
{
    public class Query
    {
        [Authorize]
        [GraphQLName("GetProductsAsync")]
        public async Task<List<ProductModel>> GetProductsAsync(
              int UserId,
              [Service] IProductService productService) // <-- Inject here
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

    }
}
