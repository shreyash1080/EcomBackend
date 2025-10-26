using System;
using System.Collections.Generic;

namespace Application.Models.Ecommerce.Orders;

// NOSONAR
public partial class PaymentMethodTypeModel
{
    public byte PaymentMethodId { get; set; }

    public string Name { get; set; }

    public virtual ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();
}
