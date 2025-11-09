
using Core.Entities.Ecommerce.Data.OrdersDb;

namespace Core.Entities.Ecommerce.Data.OrdersDb;
// NOSONAR
public partial class OrderStatusHistory
{
    public long HistoryId { get; set; }

    public long OrderId { get; set; }

    public byte OrderStatusId { get; set; }

    public DateTime StatusDate { get; set; }

    public string ChangedBy { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual OrderStatusType OrderStatus { get; set; } = null!;
}
