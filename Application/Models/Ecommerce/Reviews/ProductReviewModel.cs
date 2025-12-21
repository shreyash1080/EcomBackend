using Application.Models.Ecommerce.Orders;
using Core.Entities.Ecommerce.Data.OrdersDb;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Ecommerce.Reviews
{
    public class ProductReviewModel
    {
        public int ReviewId { get; set; }

        public int ProductId { get; set; }

        public int UserId { get; set; }

        public long? OrderItemId { get; set; }

        public string Title { get; set; } = null!;

        public string? ReviewDescription { get; set; }

        public byte RatingValue { get; set; }

        public DateTime? CreatedDate { get; set; }

        public bool? IsApproved { get; set; }

        public virtual OrderItemModel OrderItem { get; set; }

        public virtual ICollection<ReviewImageModel> ReviewImages { get; set; } = new List<ReviewImageModel>();
    }
}
