using Application.Models.AdminDashboard;
using Application.Models.Ecommerce;
using Application.Services.AdminDashboard;
using Application.Services.ECommerce;
using Common.Response;
using Core.Entities;
using HotChocolate;
using HotChocolate.Authorization;
using Microsoft.Graph.Models;

namespace API.GraphQl.ECommerce 
{
    [ExtendObjectType("Query")]
    public class QueryEcom
    {
        private readonly EcomProductService _productService;
        //private readonly UserService _userService;

        public QueryEcom(EcomProductService productService)// // Inject ProductService in constructor
        {
            _productService = productService;
            // _userService = userService;Implement letter IMP
        }

        [Authorize]
        [GraphQLName("GetEcomProductsAsync")]
        public async Task<ServiceResponse<List<EcomProductModel>>> GetEcomProductsAsync(List<string> category, int limit)
    => await _productService.GetEcomProductsAsync(category, limit);

        [Authorize]
        [GraphQLName("GetEcomProductByIdAsync")]
        public async Task<ServiceResponse<EcomProductModel>> GetEcomProductByIdAsync(int productId) => await _productService.GetEcomProductByIdAsync(productId);


        //[GraphQLName("GetUserLoginAsync")]
        //public async Task<string> GetUserLoginAsync(string email, string password)
        //{
        //    return await _userService.GetUserLoginServiceAsync(email, password);
        //}

        [Authorize]
        [GraphQLName("GetAvailableOffers")]
        public async Task<ServiceResponse<List<AvailableOffersModel>>> GetAvailableOffers(int productId) => await _productService.GetAvailableOffers(productId);

    }
}
