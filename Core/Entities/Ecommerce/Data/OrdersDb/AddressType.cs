using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Index("Name", Name = "UQ__AddressT__737584F6122B1EDF", IsUnique = true)]
public partial class AddressType
{
    [Key]
    public byte AddressTypeId { get; set; }

    [StringLength(20)]
    public string Name { get; set; } = null!;

    [InverseProperty("AddressType")]
    public virtual ICollection<OrderAddress> OrderAddresses { get; set; } = new List<OrderAddress>();
}
