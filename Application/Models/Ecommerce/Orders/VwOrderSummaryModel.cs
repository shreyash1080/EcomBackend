using System;
using System.Collections.Generic;

namespace Infrastructure.Data.OrdersDb;
// NOSONAR
public partial class VwOrderSummaryModel
{
    public long OrderId { get; set; }

    public long CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public byte OrderStatusId { get; set; }

    public byte PaymentStatusId { get; set; }

    public string? OrderStatus { get; set; }

    public string? PaymentStatus { get; set; }

    public decimal ShippingAmount { get; set; }

    public decimal Subtotal { get; set; }

    public decimal TotalTax { get; set; }

    public decimal TotalDiscount { get; set; }

    public decimal? GrandTotal { get; set; }
}
