
using Core.Entities.Ecommerce.Data.OrdersDb;

namespace Core.Entities.Ecommerce.Data.OrdersDb;
// NOSONAR
public partial class OrderStatusType
{
    public byte OrderStatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
