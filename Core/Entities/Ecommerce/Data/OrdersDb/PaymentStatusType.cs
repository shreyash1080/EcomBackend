using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Index("Name", Name = "UQ__PaymentS__737584F67EB824E6", IsUnique = true)]
public partial class PaymentStatusType
{
    [Key]
    public byte PaymentStatusId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [InverseProperty("PaymentStatus")]
    public virtual ICollection<OrderPayment> OrderPayments { get; set; } = new List<OrderPayment>();

    [InverseProperty("PaymentStatus")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
