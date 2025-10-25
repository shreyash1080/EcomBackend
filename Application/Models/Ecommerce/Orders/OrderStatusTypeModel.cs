using System;
using System.Collections.Generic;

namespace Application.Models.Ecommerce.Orders;
// NOSONAR
public partial class OrderStatusTypeModel
{
    public byte OrderStatusId { get; set; }

    public string Name { get; set; }

    public virtual ICollection<OrderStatusHistoryModel> OrderStatusHistories { get; set; } = new List<OrderStatusHistoryModel>();

    public virtual ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();
}
