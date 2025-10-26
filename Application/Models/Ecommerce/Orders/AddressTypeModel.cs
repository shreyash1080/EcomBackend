using System;
using System.Collections.Generic;

namespace Application.Models.Ecommerce.Orders;

// NOSONAR
public partial class AddressTypeModel
{
    public byte AddressTypeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<OrderAddressModel> OrderAddresses { get; set; } = new List<OrderAddressModel>();
}
