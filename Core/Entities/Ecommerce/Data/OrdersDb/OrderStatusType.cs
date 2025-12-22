using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;


[Index("Name", Name = "UQ__OrderSta__737584F62AA8FAB3", IsUnique = true)]
public partial class OrderStatusType
{
    [Key]
    public byte OrderStatusId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [InverseProperty("OrderStatus")]
    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    [InverseProperty("OrderStatus")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
