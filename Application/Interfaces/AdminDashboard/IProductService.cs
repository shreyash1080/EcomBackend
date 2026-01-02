using Application.Models;
using Application.Models.AdminDashboard;
using Common.Response;
using Core.Entities;
using Core.Entities.AdminDashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.AdminDashboard
{
    public interface IProductService
    {

        Task<List<ProductModel>> GetProductsAsync(int UserId);
        Task<ServiceResponse<ProductModel>> AddProductServiceAsync(ProductModel productModel, IEnumerable<ProductAttributesModel>? attributesModel);
        Task<ServiceResponse<string>> DeleteProductServiceAsync(int productId);

        // Task<bool> PublishProductAsync(Product product);
        Task<ServiceResponse<UpdateProductModel>> UpdateProductServiceAsync(UpdateProductModel productModel);

        Task<ServiceResponse<ProductImage>> UploadProductImageServiceAsync(ProductImageModel model);

        Task<ServiceResponse<List<DashboardWidgetModel>>> GetDashboardLayoutServiceAsync();
    }
}
