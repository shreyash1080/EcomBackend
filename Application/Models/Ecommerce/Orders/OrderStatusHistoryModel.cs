using System;
using System.Collections.Generic;

namespace Application.Models.Ecommerce.Orders;
// NOSONAR
public partial class OrderStatusHistoryModel
{
    public long HistoryId { get; set; }

    public long OrderId { get; set; }

    public byte OrderStatusId { get; set; }

    public DateTime StatusDate { get; set; }

    public string ChangedBy { get; set; }

    public string? Notes { get; set; }

    public virtual OrderModel Order { get; set; }

    public virtual OrderStatusTypeModel OrderStatus { get; set; } 
}
