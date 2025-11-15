using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Index("Name", Name = "UQ__PaymentM__737584F6EE455513", IsUnique = true)]
public partial class PaymentMethodType
{
    [Key]
    public byte PaymentMethodId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [InverseProperty("PaymentMethod")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
