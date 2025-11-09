using Application.Models.Ecommerce.Orders;
using HotChocolate.Types;

namespace API.GraphQl.Ecommerce.Orders.Types.InputType
{
    public class OrderInput : InputObjectType<OrderModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<OrderModel> descriptor)
        {
            descriptor.Name("OrderInput");

            // === 1. Fields the Client MUST Send ===
            descriptor.Field(f => f.CustomerId).Type<NonNullType<IdType>>();
            descriptor.Field(f => f.PaymentMethodId).Type<NonNullType<ByteType>>();
            descriptor.Field(f => f.ShippingAmount).Type<NonNullType<DecimalType>>();
            descriptor.Field(f => f.ShippingMethod).Type<StringType>();
            descriptor.Field(f => f.OrderItems).Type<NonNullType<ListType<NonNullType<OrderItemInput>>>>();
            descriptor.Field(f => f.OrderAddresses).Type<NonNullType<ListType<NonNullType<OrderAddressInput>>>>();

            // === 2. Fields the Client MAY Send ===

            descriptor.Field(f => f.Notes).Type<StringType>();
            descriptor.Ignore(f => f.PaymentMethod);


            descriptor.Ignore(f => f.PaymentStatus);//will add this once payment gateway is integrated
            descriptor.Ignore(f => f.PaymentMethodId);//will add this once payment gateway is integrated


            descriptor.Ignore(f => f.OrderId);
            descriptor.Ignore(f => f.OrderDate);
            descriptor.Ignore(f => f.OrderStatusId);       // Server sets initially
            descriptor.Ignore(f => f.PaymentStatusId);     // Server sets based on payment
            descriptor.Ignore(f => f.TrackingNumber);      // Server sets later

            // === 4. Navigation/Complex Properties for RESPONSE ONLY (MUST be IGNORED on input) ===
            descriptor.Ignore(f => f.OrderPayments);
            descriptor.Ignore(f => f.OrderStatus);
            descriptor.Ignore(f => f.OrderStatusHistories);

        }
    }
}