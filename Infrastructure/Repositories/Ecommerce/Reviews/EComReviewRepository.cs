using Core.Entities.Ecommerce;
using Core.Entities.Ecommerce.data;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using Core.ReadOnlyModel;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; 
using System.Data;

namespace Infrastructure.Repositories.Ecommerce.Reviews
{
    public class EComReviewRepository : IReviewRepository
    {
        private readonly OrdersContext _ordersContext;
        private readonly string _connectionString;

        public EComReviewRepository(OrdersContext ordersContext, IConfiguration configuration)
        {
            _ordersContext = ordersContext;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<bool> AddProductRatingAsync(ProductReview rating)
        {
            await _ordersContext.ProductReviews.AddAsync(rating);
            var result = await _ordersContext.SaveChangesAsync();


            var connection = _ordersContext.Database.GetDbConnection();

            var updateSql = @"
                    UPDATE [ProductDb].[dbo].[Products]
                    SET 
                        AvgRating = (SELECT AVG(CAST(RatingValue AS DECIMAL(3,2))) FROM ProductReviews WHERE ProductId = @Pid),
                        ReviewCount = (SELECT COUNT(*) FROM ProductReviews WHERE ProductId = @Pid)
                    WHERE Id = @Pid";

            // Pass the ProductId from the 'rating' object you just saved
            await connection.ExecuteAsync(updateSql, new { Pid = rating.ProductId });

            return result > 0;
        }

        public async Task<List<ProductReviewReadModel>> GetReviewByProductId(long productId)
        {
            using var connection = _ordersContext.Database.GetDbConnection();
            await connection.OpenAsync();

            var reviews = await connection.QueryAsync<ProductReviewReadModel>(
                "sp_GetReviewsForProduct",
                new { ProductId = productId },
                commandType: CommandType.StoredProcedure
            );

            return reviews.ToList();
        }


    }
}