using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafkaProducer.Models
{
  
        public record UserKey(int UserId);
        public record UserEvent(string Name, string Email);

        // Key for order-related events
        public record OrderKey(long OrderId);

        // Payload for an Order Created event
        public record OrderEvent(
            long OrderId,
            long CustomerId,
            DateTime OrderDate,
            decimal GrandTotal,
            List<OrderItemDetail> Items,
            ShippingAddressInfo ShippingAddress
        )
        {
            // Add this empty constructor
            public OrderEvent() : this(0, 0, default, 0, new List<OrderItemDetail>(), default!) { }
        }

        // Details for each item
        public record OrderItemDetail(
            long ProductId,
            int Quantity,
            decimal UnitPrice
        )
        {
            // Add this empty constructor if needed by the serializer
            public OrderItemDetail() : this(0, 0, 0) { }
        }

        // Shipping address details
        public record ShippingAddressInfo(
            string FirstName,
            string LastName,
            string Email,
            string Phone,
            string AddressLine1,
            string? AddressLine2,
            string City,
            string State,
            string PostalCode,
            string Country
        )
        {
            // Add this empty constructor if needed by the serializer
            public ShippingAddressInfo() : this(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, null, string.Empty, string.Empty, string.Empty, string.Empty) { }
        }
    }


