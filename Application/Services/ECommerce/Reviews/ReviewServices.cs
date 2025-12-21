using Application.Interfaces;
using Application.Interfaces.ECommerce.Reviews;
using Application.Models.Ecommerce.Reviews;
using AutoMapper;
using Common.Response;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using Microsoft.Extensions.Logging;

namespace Application.Services.ECommerce.Reviews
{
    public class ReviewServices : IReviewServices
    {
        private readonly IReviewRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<ReviewServices> _logger;

        public ReviewServices(IReviewRepository repository,IMapper mapper,ILogger<ReviewServices> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ServiceResponse<bool>> AddProductRatingAsync(ProductReviewModel reviewModel)
        {
            var response = new ServiceResponse<bool>();

            try
            {
                var reviewEntity = _mapper.Map<ProductReview>(reviewModel);

                if (reviewModel.ReviewImages != null && reviewModel.ReviewImages.Count > 0)
                {
                    reviewEntity.ReviewImages = new List<ReviewImage>();

                    foreach (var imgModel in reviewModel.ReviewImages)
                    {
                        reviewEntity.ReviewImages.Add(new ReviewImage
                        {
                            ImageData = imgModel.ImageData,
                            MimeType = imgModel.MimeType
                        });
                    }
                }

                var res = await _repository.AddProductRatingAsync(reviewEntity);


                response.Data = res;
                response.Success = true;
                response.Message = "Review submitted successfully";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<ServiceResponse<ProductReviewsGraphResponse>> GetReviewByProductId(long productId)
        {
            var response = new ServiceResponse<ProductReviewsGraphResponse>();

            try
            {
               var reviewReadModels = await _repository.GetReviewByProductId(productId);
                var reviewDtos = _mapper.Map<List<ProductReviewDto>>(reviewReadModels);

                // 🔹 Calculate rating summary HERE
                var totalReviews = reviewDtos.Count;

                var avgRating = totalReviews == 0
                    ? 0
                    : Math.Round(reviewDtos.Average(r => r.RatingValue), 1);

                var breakdown = reviewDtos
                    .GroupBy(r => r.RatingValue)
                    .Select(g => new RatingBreakdownDto
                    {
                        Stars = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(x => x.Stars)
                    .ToList();

                response.Data = new ProductReviewsGraphResponse
                {
                    Reviews = reviewDtos,
                    RatingSummary = new ProductRatingSummaryDto
                    {
                        AvgRating = (decimal)avgRating,
                        TotalReviews = totalReviews,
                        Breakdown = breakdown
                    }
                };

                response.Success = true;
                response.Message = "Reviews fetched successfully";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }



    }
}