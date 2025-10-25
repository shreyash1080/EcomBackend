using System;
using System.Collections.Generic;

namespace Application.Models.Ecommerce.Orders;
// NOSONAR
public partial class OrderPaymentModel
{
    public long PaymentId { get; set; }

    public long OrderId { get; set; }

    public string TransactionId { get; set; }

    public string PaymentGateway { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public byte PaymentStatusId { get; set; }

    public string Currency { get; set; }

    public string? PaymentMethodDetails { get; set; }

    public virtual OrderModel Order { get; set; }

    public virtual PaymentStatusTypeModel PaymentStatus { get; set; }
}
