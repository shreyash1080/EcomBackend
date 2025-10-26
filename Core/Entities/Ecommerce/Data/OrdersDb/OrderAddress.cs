using System;
using System.Collections.Generic;

namespace Core.Entities.Ecommerce.Data.OrdersDb;
// NOSONAR
public partial class OrderAddress
{
    public long AddressId { get; set; }

    public long OrderId { get; set; }

    public byte AddressTypeId { get; set; }

    public long? UserAddressId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string AddressLine1 { get; set; } = null!;

    public string? AddressLine2 { get; set; }

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string Country { get; set; } = null!;

    public virtual AddressType AddressType { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
