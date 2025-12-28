using Application.Models.Ecommerce;
using Application.Models.Ecommerce.Orders;
using Common.Response;
using Core.Entities.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.ECommerce
{
    public interface IEcomProductService
    {

        Task<ServiceResponse<List<EcomProductModel>>> GetEcomProductsAsync(List<string> category, int limit);
        Task<ServiceResponse<EcomProductModel>> GetEcomProductByIdAsync(int productId);
        Task<ServiceResponse<List<AvailableOffersModel>>> GetAvailableOffers(int productId);
        Task<ServiceResponse<List<SearchProductModel>>> SearchProductAsync(string searchTerm);

        Task<ServiceResponse<PaginatedResult<EcomProductModel>>> GetProductsWithFilterAsync(ProductFilterInput filter, int page, int pageSize);
    }
}
