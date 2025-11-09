using Core.Entities.Ecommerce;

namespace Core.Interfaces.Ecommerce
{
    public interface IEcomProductRepository
    {
        Task<IEnumerable<EcomProductEntity>> GetEcomProductsAsync(List<string> category, int limit);
        Task<EcomProductEntity> GetEcomProductByIdAsync(int productId);
        Task<IEnumerable<AvailableOffers>> GetAvailableOffers(int productId);
        Task<IEnumerable<SearchProduct>> SearchProductsAsync(string searchTerm);

    }

}
