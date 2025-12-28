using Common.Response;
using Core.Entities.Ecommerce;
using Core.Entities.Ecommerce.Data.OrdersDb;

namespace Core.Interfaces.Ecommerce
{
    public interface IEcomProductRepository
    {
        Task<IEnumerable<EcomProductEntity>> GetEcomProductsAsync(List<string> category, int limit);
        Task<EcomProductEntity> GetEcomProductByIdAsync(int productId);
        Task<IEnumerable<AvailableOffers>> GetAvailableOffers(int productId);
        Task<IEnumerable<SearchProduct>> SearchProductsAsync(string searchTerm);

        Task<PaginatedResult<EcomProductEntity>> GetProductsWithFilterAsync(ProductFilterInput filter, int page, int pageSize);

    }

}
