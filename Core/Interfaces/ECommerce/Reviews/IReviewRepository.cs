using Core.Entities.Ecommerce;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.ReadOnlyModel;
using System.Threading.Tasks;

namespace Core.Interfaces.Ecommerce.Orders
{
    public interface IReviewRepository
    {
       

        Task<bool> AddProductRatingAsync(ProductReview rating);

        Task<List<ProductReviewReadModel>> GetReviewByProductId(long productId);
    }
}