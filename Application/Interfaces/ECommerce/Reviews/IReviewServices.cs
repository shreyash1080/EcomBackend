using Application.Models.Ecommerce.Orders;
using Application.Models.Ecommerce.Reviews;
using Common.Response;
using Core.Entities.Ecommerce.Data.OrdersDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.ECommerce.Reviews
{
    public interface IReviewServices
    {
        Task<ServiceResponse<bool>> AddProductRatingAsync(ProductReviewModel reviewModel);

        Task<ServiceResponse<ProductReviewsGraphResponse>> GetReviewByProductId(long productId);

    }
}
