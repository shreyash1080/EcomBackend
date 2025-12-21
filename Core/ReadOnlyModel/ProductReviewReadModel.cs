using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ReadOnlyModel
{
    public class ProductReviewReadModel
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public long? OrderItemId { get; set; }

        public string Title { get; set; } = null!;
        public string? ReviewDescription { get; set; }
        public byte RatingValue { get; set; }
        public DateTime? CreatedDate { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }

}
