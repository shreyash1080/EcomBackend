using System;
using System.Collections.Generic;

namespace Application.Models.Ecommerce.Orders;
// NOSONAR

public partial class PaymentStatusTypeModel
{
    public byte PaymentStatusId { get; set; }

    public string Name { get; set; }

    public virtual ICollection<OrderPaymentModel> OrderPayments { get; set; } = new List<OrderPaymentModel>();

    public virtual ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();
}
