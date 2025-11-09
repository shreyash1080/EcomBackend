// In Application/AutoMapping/Orders/OrdersMappingProfile.cs (or a new KafkaMappingProfile.cs)
using AutoMapper;
using Core.Entities.Ecommerce.Data.OrdersDb; // Your Order entity
using KafkaProducer.Avro.Generated; // Your Kafka DTOs (OrderEvent, OrderItemDetail, etc.)
using System.Linq;

namespace Application.AutoMapping.Orders
{
    public class OrdersKafkaMappingProfile : Profile // Or add to existing OrdersMappingProfile
    {
        public OrdersKafkaMappingProfile()
        {
            // --- Mapping for OrderItems ---
            CreateMap<OrderItem, OrderItemDetail>(); // Simple mapping

            // --- Mapping for OrderAddress ---
            CreateMap<OrderAddress, ShippingAddressInfo>(); // Simple mapping

            // --- Mapping for the Main Order Event ---
            CreateMap<Order, OrderEvent>()
                // Map simple properties directly
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.OrderDate))

                // Map OrderItems collection using the OrderItemDetail mapping
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems))

                // Map Shipping Address by finding the correct one
                .ForMember(dest => dest.ShippingAddress, opt => opt.MapFrom(src =>
                    // Find the address with AddressTypeId = 1 (Shipping)
                    src.OrderAddresses.FirstOrDefault(addr => addr.AddressTypeId == 1)
                 // If not found, ShippingAddress will be null, which is handled by Avro schema union
                 ))

                // Calculate GrandTotal during mapping
                .ForMember(dest => dest.GrandTotal, opt => opt.MapFrom(src =>
                     // Calculate based on the SOURCE entity items
                     src.OrderItems.Sum(oi => (oi.Quantity * oi.UnitPrice) - oi.DiscountAmount + oi.TaxAmount) + src.ShippingAmount
                 ));
        }
    }
}