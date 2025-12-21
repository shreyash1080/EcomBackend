using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Ecommerce.Reviews
{

    public class ProductReviewsGraphResponse
    {
        public List<ProductReviewDto> Reviews { get; set; } = new();
        public ProductRatingSummaryDto? RatingSummary { get; set; }
    }

    public class ProductReviewDto
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }

        public string Title { get; set; } = null!;
        public string? ReviewDescription { get; set; }

        public DateTime ReviewDate { get; set; }

        public byte RatingValue { get; set; }      // Rating given by this reviewer
        public string ReviewerName { get; set; } = null!;
    }

    public class ProductRatingSummaryDto
    {
        public decimal AvgRating { get; set; }
        public int TotalReviews { get; set; }

        // Optional – populate only when needed
        public List<RatingBreakdownDto>? Breakdown { get; set; }
    }

    public class RatingBreakdownDto
    {
        public int Stars { get; set; }   // 1..5
        public int Count { get; set; }
    }
}
