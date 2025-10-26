using System;
using System.Collections.Generic;

namespace Core.Entities.Ecommerce.Data.OrdersDb;
// NOSONAR
public partial class AddressType
{
    public byte AddressTypeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<OrderAddress> OrderAddresses { get; set; } = new List<OrderAddress>();
}
