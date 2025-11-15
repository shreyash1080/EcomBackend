using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Keyless]
public partial class VwOrderSummary
{
    public long OrderId { get; set; }

    public long CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime OrderDate { get; set; }

    public byte OrderStatusId { get; set; }

    public byte PaymentStatusId { get; set; }

    [StringLength(50)]
    public string? OrderStatus { get; set; }

    [StringLength(50)]
    public string? PaymentStatus { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ShippingAmount { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal TotalTax { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal TotalDiscount { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal? GrandTotal { get; set; }
}
