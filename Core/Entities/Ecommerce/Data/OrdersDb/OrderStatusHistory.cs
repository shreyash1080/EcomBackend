using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Table("OrderStatusHistory")]
[Index("OrderId", Name = "IX_OrderStatusHistory_OrderId")]
public partial class OrderStatusHistory
{
    [Key]
    public long HistoryId { get; set; }

    public long OrderId { get; set; }

    public byte OrderStatusId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StatusDate { get; set; }

    [StringLength(100)]
    public string ChangedBy { get; set; } = null!;

    public string? Notes { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderStatusHistories")]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey("OrderStatusId")]
    [InverseProperty("OrderStatusHistories")]
    public virtual OrderStatusType OrderStatus { get; set; } = null!;
}
