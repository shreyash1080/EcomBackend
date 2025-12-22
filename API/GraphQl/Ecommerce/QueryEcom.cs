using Application.Interfaces.ECommerce;
using Application.Interfaces.ECommerce.Orders;
using Application.Interfaces.ECommerce.Reviews;
using Application.Interfaces.ECommerce.Users;
using Application.Models.Ecommerce;
using Application.Models.Ecommerce.Orders;
using Application.Models.Ecommerce.Reviews;
using Application.Models.Ecommerce.Users;
using Common.Response;
using Core.Entities.Ecommerce;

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

        [GraphQLName("GetOrdersForUser")]
        public async Task<ServiceResponse<List<OrderDetailsResponse>>> GetOrdersForUser(long userId,
            [Service] IOrderServices orderService)
        {
            return await orderService.GetOrderDetailsByUserId(userId);
        }

        [GraphQLName("getProductReviews")]
        public async Task<ProductReviewsGraphResponse> GetProductReviews(long productId, [Service] IReviewServices reviewService)
        {
            var result = await reviewService.GetReviewByProductId(productId);

            if (!result.Success || result.Data == null)
            {
                throw new GraphQLException(result.Message);
            }

            return new ProductReviewsGraphResponse
            {
                Reviews = result.Data.Reviews,
                RatingSummary = result.Data.RatingSummary
            };

        }


        [GraphQLName("GetProductsWithFilterAsync")]
        public async Task<ServiceResponse<PaginatedResult<EcomProductModel>>> GetProductsWithFilterAsync(int page, int pageSize, ProductFilterInput filter,
            [Service] IEcomProductService productService)
        {
            var result = await productService.GetProductsWithFilterAsync(filter, page, pageSize);

            if (result.Success == false)
            {
                throw new GraphQLException(result.Message);
            }
            return result;

        }
    }
}
