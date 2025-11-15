using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Table("OrderAddress")]
[Index("OrderId", Name = "IX_OrderAddress_OrderId")]
[Index("OrderId", "AddressTypeId", Name = "UC_OrderAddress_OrderId_AddressTypeId", IsUnique = true)]
public partial class OrderAddress
{
    [Key]
    public long AddressId { get; set; }

    public long OrderId { get; set; }

    public byte AddressTypeId { get; set; }

    public long? UserAddressId { get; set; }

    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [StringLength(255)]
    public string Email { get; set; } = null!;

    [StringLength(50)]
    public string Phone { get; set; } = null!;

    [StringLength(255)]
    public string AddressLine1 { get; set; } = null!;

    [StringLength(255)]
    public string? AddressLine2 { get; set; }

    [StringLength(100)]
    public string City { get; set; } = null!;

    [StringLength(100)]
    public string State { get; set; } = null!;

    [StringLength(20)]
    public string PostalCode { get; set; } = null!;

    [StringLength(100)]
    public string Country { get; set; } = null!;

    [ForeignKey("AddressTypeId")]
    [InverseProperty("OrderAddresses")]
    public virtual AddressType AddressType { get; set; } = null!;

    [ForeignKey("OrderId")]
    [InverseProperty("OrderAddresses")]
    public virtual Order Order { get; set; } = null!;
}
