using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Index("ProductId", Name = "IX_ProductReviews_ProductId")]
public partial class ProductReview
{
    [Key]
    public int ReviewId { get; set; }

    public int ProductId { get; set; }

    public int UserId { get; set; }

    public long? OrderItemId { get; set; }

    [StringLength(250)]
    public string Title { get; set; } = null!;

    public string? ReviewDescription { get; set; }

    public byte RatingValue { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? IsApproved { get; set; }

    [ForeignKey("OrderItemId")]
    [InverseProperty("ProductReviews")]
    public virtual OrderItem? OrderItem { get; set; }

    [InverseProperty("Review")]
    public virtual ICollection<ReviewImage> ReviewImages { get; set; } = new List<ReviewImage>();
}
