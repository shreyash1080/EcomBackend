using Application.Models;
using Application.Models.Ecommerce.Orders;
using AutoMapper;
using Core.Entities.Ecommerce;
using Core.Entities.Ecommerce.Data.OrdersDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.AutoMapping.Ecommerce.Orders
{
    public class OrdersMappingProfile: Profile
    {

        public OrdersMappingProfile()
        {
            CreateMap<Order, OrderModel>()
                 // --- ADD THIS LINE ---
                 .ForMember(dest => dest.OrderStatus, opt => opt.Ignore()) // Ignore the complex object
                                                                           // --------------------
                                                                           // Add ignores for other complex navigation properties you don't need immediately after creation
                 .ForMember(dest => dest.PaymentMethod, opt => opt.Ignore())
                 .ForMember(dest => dest.PaymentStatus, opt => opt.Ignore())
                 .ForMember(dest => dest.OrderPayments, opt => opt.Ignore()) // You don't usually return payments right after creation
                 .ForMember(dest => dest.OrderStatusHistories, opt => opt.Ignore()); // History is usually fetched separately

            // Your other mappings (e.g., Model -> Entity, OrderItem mappings, etc.)
            CreateMap<OrderModel, Order>();

            CreateMap<OrderItem, OrderItemModel>();
            CreateMap<OrderItemModel, OrderItem>();

            CreateMap<OrderAddress, OrderAddressModel>();
            CreateMap<OrderAddressModel, OrderAddress>();

            CreateMap<AddressType, AddressTypeModel>();
            CreateMap<AddressTypeModel, AddressType>();

            CreateMap<OrderPayment, OrderPaymentModel>();
            CreateMap<OrderPaymentModel, OrderPayment>();

            CreateMap<OrderStatusType, OrderStatusTypeModel>();
            CreateMap<OrderStatusTypeModel, OrderStatusType>();

            CreateMap<PaymentMethodType, PaymentMethodTypeModel>();
            CreateMap<PaymentMethodTypeModel, PaymentMethodType>();

            CreateMap<PaymentStatusType, PaymentStatusTypeModel>();
            CreateMap<PaymentStatusTypeModel, PaymentStatusType>();
        }
    }
}
