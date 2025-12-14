using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Ecommerce.Orders
{
    public class OrderDetailsResponse
    {
        public long OrderId { get; set; }
        public long CustomerId { get; set; }
        public DateTime OrderDate { get; set; }

        public byte OrderStatusId { get; set; }
        public byte PaymentStatusId { get; set; }

        public decimal ShippingAmount { get; set; }
        public string? ShippingMethod { get; set; }

        public List<OrderItemResponse> Items { get; set; } = new();
        public OrderAddressModel? Address { get; set; }
    }
}
