using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Index("ReviewId", Name = "IX_ReviewImages_ReviewId")]
public partial class ReviewImage
{
    [Key]
    public int ImageId { get; set; }

    public int ReviewId { get; set; }

    public byte[] ImageData { get; set; } = null!;

    [StringLength(100)]
    public string MimeType { get; set; } = null!;

    [ForeignKey("ReviewId")]
    [InverseProperty("ReviewImages")]
    public virtual ProductReview Review { get; set; } = null!;
}
