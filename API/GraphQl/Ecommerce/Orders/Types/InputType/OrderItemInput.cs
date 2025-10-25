using Application.Models.Ecommerce.Orders;
using HotChocolate.Types;

namespace API.GraphQl.Ecommerce.Orders.Types.InputType
{
    public class OrderItemInput : InputObjectType<OrderItemModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<OrderItemModel> descriptor)
        {
            descriptor.Name("OrderItemInput");

            // === Fields Client MUST Send ===
            descriptor.Field(f => f.ProductId).Type<NonNullType<IdType>>();
            descriptor.Field(f => f.Quantity).Type<NonNullType<IntType>>();
            descriptor.Field(f => f.UnitPrice).Type<NonNullType<DecimalType>>(); // Price confirmed by client

            // === Fields Client MAY Send (if calculated client-side) ===
            descriptor.Field(f => f.VariantId).Type<IdType>(); // Optional
            // Specify types for numeric fields
            descriptor.Field(f => f.DiscountAmount).Type<DecimalType>().DefaultValue(0.0m);
            descriptor.Field(f => f.TaxAmount).Type<DecimalType>().DefaultValue(0.0m);

            // === Fields Server Sets or Calculates (IGNORE on input) ===
            descriptor.Ignore(f => f.OrderItemId);
            descriptor.Ignore(f => f.OrderId);
            descriptor.Ignore(f => f.Order);       // Navigation property
        }
    }
}