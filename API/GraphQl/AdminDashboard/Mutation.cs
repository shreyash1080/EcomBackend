using Application.Interfaces;
using Application.Models.AdminDashboard;
using Application.Services.AdminDashboard;
using Common.Response;
using Core.Entities;
using HotChocolate.Authorization;

namespace API.GraphQl.AdminDashboard
{
    public class Mutation
    {

        public async Task<QLResponseUserModel> AddUsersAsync(UserModel userInput, [Service] UserService userService)
        {

            return await userService.AddUsersServiceAsync(userInput);
        }

        [Authorize]
        public async Task<ServiceResponse<string>> DeleteProductAsync(int productId, [Service] ProductService productService)
        {
            var result = await productService.DeleteProductServiceAsync(productId);
            return result;
        }

        [Authorize]
        public async Task<ServiceResponse<ProductModel>> AddProductAsync(ProductModel productModel, [Service] ProductService productService)
        {
            return await productService.AddProductServiceAsync(productModel);
        }

        [Authorize]
        public async Task<ServiceResponse<UpdateProductModel>> UpdateProductAsync(UpdateProductModel UpdateProductModel, [Service] ProductService productService)
        {
            return await productService.UpdateProductServiceAsync(UpdateProductModel);
        }
    }
}
