using Application.Models;
using Application.Models.Ecommerce.Orders;
using Application.Models.Ecommerce.Reviews;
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
                 .ForMember(dest => dest.OrderStatus, opt => opt.Ignore())                                                                          
                 .ForMember(dest => dest.PaymentMethod, opt => opt.Ignore())
                 .ForMember(dest => dest.PaymentStatus, opt => opt.Ignore())
                 .ForMember(dest => dest.OrderPayments, opt => opt.Ignore()) 
                 .ForMember(dest => dest.OrderStatusHistories, opt => opt.Ignore());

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

            CreateMap<ProductReview, ProductReviewModel>();
            CreateMap<ProductReviewModel, ProductReview>();

            CreateMap<ReviewImage, ReviewImageModel>();
            CreateMap<ReviewImageModel, ReviewImage>();

        }
    }
}
