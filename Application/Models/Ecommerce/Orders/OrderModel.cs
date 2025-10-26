using System;
using System.Collections.Generic;

namespace Application.Models.Ecommerce.Orders;
// NOSONAR
public partial class OrderModel
{
    public long OrderId { get; set; }

    public long CustomerId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public byte OrderStatusId { get; set; }

    public byte PaymentMethodId { get; set; }

    public byte PaymentStatusId { get; set; }

    public decimal ShippingAmount { get; set; }

    public string? ShippingMethod { get; set; }

    public string? TrackingNumber { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<OrderAddressModel> OrderAddresses { get; set; } = new List<OrderAddressModel>();

    public virtual ICollection<OrderItemModel> OrderItems { get; set; } = new List<OrderItemModel>();

    public virtual ICollection<OrderPaymentModel> OrderPayments { get; set; } = new List<OrderPaymentModel>();

    public virtual OrderStatusTypeModel OrderStatus { get; set; }
    public virtual ICollection<OrderStatusHistoryModel> OrderStatusHistories { get; set; } = new List<OrderStatusHistoryModel>();

    public virtual PaymentMethodTypeModel PaymentMethod { get; set; }

    public virtual PaymentStatusTypeModel PaymentStatus { get; set; } 
}
