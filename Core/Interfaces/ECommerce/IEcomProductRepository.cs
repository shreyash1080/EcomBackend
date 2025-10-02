using Common.Response;
using Core.Entities.AdminDashboard;
using Core.Entities.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.Ecommerce
{
    public interface IEcomProductRepository
    {
        Task<IEnumerable<EcomProductEntity>> GetEcomProductsAsync(List<string> category, int limit);
        Task<EcomProductEntity> GetEcomProductByIdAsync(int productId);
        Task<IEnumerable<AvailableOffers>> GetAvailableOffers(int productId);
        Task<IEnumerable<SearchProduct>> SearchProductsAsync(string searchTerm);

        Task<IEnumerable<AvailableOffers>> GetAvailableOffers(int productId);

    }

}
