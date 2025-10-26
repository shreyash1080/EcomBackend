using System;
using System.Collections.Generic;

namespace Core.Entities.Ecommerce.Data.OrdersDb;
// NOSONAR
public partial class PaymentStatusType
{
    public byte PaymentStatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<OrderPayment> OrderPayments { get; set; } = new List<OrderPayment>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
