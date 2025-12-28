using Application.Interfaces.AdminDashboard;
using Application.Interfaces.ECommerce.Orders;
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
        [GraphQLName("AddAdminDashUsersAsync")]
        public async Task<ServiceResponse<ResponseUserModel>> AddUsersAsync(UserModel userInput, [Service] IUserService userService)
        {

            return await userService.AddUsersServiceAsync(userInput);
        }

        [Authorize]
        public async Task<ServiceResponse<string>> DeleteProductAsync(int productId, [Service] IProductService productService)
        {
            var result = await productService.DeleteProductServiceAsync(productId);
            return result;
        }

       // [Authorize]
        public async Task<ServiceResponse<ProductModel>> AddProductAsync(ProductModel productModel, IEnumerable<ProductAttributesModel> productAttributesModels, [Service] IProductService productService)
        {
            return await productService.AddProductServiceAsync(productModel, productAttributesModels);
        }

        [Authorize]
        public async Task<ServiceResponse<UpdateProductModel>> UpdateProductAsync(UpdateProductModel UpdateProductModel, [Service] IProductService productService)
        {
            return await productService.UpdateProductServiceAsync(UpdateProductModel);
        }
        [Authorize]
        public async Task<ServiceResponse<ProductImage>> UploadProductImageAsync(int productId,IFile file,[Service] IProductService productService)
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

        public async Task<ServiceResponse<bool>> UpdateOrderStatus(long orderId, byte orderStatusId, [Service] IOrderServices orderService)
        {
            return  await  orderService.UpdateOrderStatus(orderId, orderStatusId);
        }

    }
}
