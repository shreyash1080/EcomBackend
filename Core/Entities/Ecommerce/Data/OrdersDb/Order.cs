using Core.Ecommerce.Data.OrdersDb;


namespace Core.Entities.Ecommerce.Data.OrdersDb;
// NOSONAR
public partial class Order
{
    public long OrderId { get; set; }

    public long CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public byte OrderStatusId { get; set; }

    public byte PaymentMethodId { get; set; }

    public byte PaymentStatusId { get; set; }

    public decimal ShippingAmount { get; set; }

    public string? ShippingMethod { get; set; }

    public string? TrackingNumber { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<OrderAddress> OrderAddresses { get; set; } = new List<OrderAddress>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<OrderPayment> OrderPayments { get; set; } = new List<OrderPayment>();

    public virtual OrderStatusType OrderStatus { get; set; } = null!;

    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    public virtual PaymentMethodType PaymentMethod { get; set; } = null!;

    public virtual PaymentStatusType PaymentStatus { get; set; } = null!;
}
