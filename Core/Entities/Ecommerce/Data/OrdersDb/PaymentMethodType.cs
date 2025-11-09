using System;
using System.Collections.Generic;

namespace Core.Entities.Ecommerce.Data.OrdersDb;
// NOSONAR
public partial class PaymentMethodType
{
    public byte PaymentMethodId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
