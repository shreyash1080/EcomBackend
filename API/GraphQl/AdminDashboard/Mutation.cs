using Application.Interfaces;
using Application.Models;
using Application.Models.AdminDashboard;
using Application.Services.AdminDashboard;
using Common.Response;
using Core.Entities;
using Core.Entities.AdminDashboard;
using HotChocolate.Authorization;

namespace API.GraphQl.AdminDashboard
{
    public class Mutation
    {

        //public async Task<ResponseUserModel> AddUsersAsync(UserModel userInput, [Service] UserService userService)
        //{

        //    return await userService.AddUsersServiceAsync(userInput);
        //}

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
        [Authorize]
        public async Task<ServiceResponse<ProductImage>> UploadProductImageAsync(int productId,IFile file,[Service] ProductService productService)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);

            var imageModel = new ProductImageModel
            {
                ImageData = memoryStream.ToArray(),
                MimeType = file.ContentType,
                ProductId = productId
            };

            return await productService.UploadProductImageServiceAsync(imageModel);
        }

    }
}
