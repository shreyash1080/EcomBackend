using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Index("OrderId", Name = "IX_OrderPayments_OrderId")]
public partial class OrderPayment
{
    [Key]
    public long PaymentId { get; set; }

    public long OrderId { get; set; }

    [StringLength(100)]
    public string TransactionId { get; set; } = null!;

    [StringLength(50)]
    public string PaymentGateway { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PaymentDate { get; set; }

    public byte PaymentStatusId { get; set; }

    [StringLength(3)]
    public string Currency { get; set; } = null!;

    public string? PaymentMethodDetails { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderPayments")]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey("PaymentStatusId")]
    [InverseProperty("OrderPayments")]
    public virtual PaymentStatusType PaymentStatus { get; set; } = null!;
}
