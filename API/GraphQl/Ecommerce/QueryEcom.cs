using Application.Interfaces.ECommerce;
using Application.Models.Ecommerce;
using Application.Interfaces.ECommerce.Users;
using Common.Response;
using Application.Models.Ecommerce.Users;
using Application.Models.Ecommerce.Orders;

namespace API.GraphQl.ECommerce 
{
    [ExtendObjectType("Query")]
    public class QueryEcom
    {
        [GraphQLName("GetUserLoginAsync")]
        public async Task<string> GetEcomUserLoginAsync(
             string email,
             string password,
             [Service] IUserServices userService) 
        {
            return await userService.GetUserLoginServiceAsync(email, password, "Customer");
        }

        [GraphQLName("GetEcomProductsAsync")]
        public async Task<ServiceResponse<List<EcomProductModel>>> GetEcomProductsAsync(
            List<string> category,
            int limit,
            [Service] IEcomProductService productService) 
        {
            return await productService.GetEcomProductsAsync(category, limit);
        }

        [GraphQLName("GetEcomProductByIdAsync")]
        public async Task<ServiceResponse<EcomProductModel>> GetEcomProductByIdAsync(
            int productId,
            [Service] IEcomProductService productService)
        {
            return await productService.GetEcomProductByIdAsync(productId);
        }

        [GraphQLName("GetAvailableOffers")]
        public async Task<ServiceResponse<List<AvailableOffersModel>>> GetAvailableOffers(
            int productId,
            [Service] IEcomProductService productService) 
        {
            return await productService.GetAvailableOffers(productId);
        }

        [GraphQLName("GetSearchProductAsync")]
        public async Task<ServiceResponse<List<SearchProductModel>>> SearchProductAsync(
            string searchTerm,
            [Service] IEcomProductService productService) 
        {
            return await productService.SearchProductAsync(searchTerm);
        }

        [GraphQLName("GetUserAddressesAsync")]
        public async Task<ServiceResponse<List<AddressModel>>> GetUserAddressesAsync(long userId,
            [Service] IEcomUserServices ecomUserService)
        {
            return await ecomUserService.GetUserAddressesAsync(userId);
        }



    }
}
