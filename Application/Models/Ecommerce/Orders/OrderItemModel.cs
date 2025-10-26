using System;
using System.Collections.Generic;

namespace Application.Models.Ecommerce.Orders;

// NOSONAR
public partial class OrderItemModel
{
    public long OrderItemId { get; set; }

    public long OrderId { get; set; }

    public long ProductId { get; set; }

    public long? VariantId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public virtual OrderModel Order { get; set; }
}
