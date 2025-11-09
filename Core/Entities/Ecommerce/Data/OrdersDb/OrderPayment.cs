using System;
using System.Collections.Generic;

namespace Core.Entities.Ecommerce.Data.OrdersDb;
// NOSONAR
public partial class OrderPayment
{
    public long PaymentId { get; set; }

    public long OrderId { get; set; }

    public string TransactionId { get; set; } = null!;

    public string PaymentGateway { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public byte PaymentStatusId { get; set; }

    public string Currency { get; set; } = null!;

    public string? PaymentMethodDetails { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual PaymentStatusType PaymentStatus { get; set; } = null!;
}
