using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Index("CustomerId", Name = "IX_Orders_CustomerId")]
[Index("OrderDate", Name = "IX_Orders_OrderDate", AllDescending = true)]
public partial class Order
{
    [Key]
    public long OrderId { get; set; }

    public long CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime OrderDate { get; set; }

    public byte OrderStatusId { get; set; }

    public byte PaymentMethodId { get; set; }

    public byte PaymentStatusId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ShippingAmount { get; set; }

    [StringLength(100)]
    public string? ShippingMethod { get; set; }

    [StringLength(100)]
    public string? TrackingNumber { get; set; }

    public string? Notes { get; set; }

    [InverseProperty("Order")]
    public virtual ICollection<OrderAddress> OrderAddresses { get; set; } = new List<OrderAddress>();

    [InverseProperty("Order")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [InverseProperty("Order")]
    public virtual ICollection<OrderPayment> OrderPayments { get; set; } = new List<OrderPayment>();

    [ForeignKey("OrderStatusId")]
    [InverseProperty("Orders")]
    public virtual OrderStatusType OrderStatus { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    [ForeignKey("PaymentMethodId")]
    [InverseProperty("Orders")]
    public virtual PaymentMethodType PaymentMethod { get; set; } = null!;

    [ForeignKey("PaymentStatusId")]
    [InverseProperty("Orders")]
    public virtual PaymentStatusType PaymentStatus { get; set; } = null!;
}
