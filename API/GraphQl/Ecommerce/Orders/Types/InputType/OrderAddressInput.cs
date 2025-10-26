using Application.Models.Ecommerce.Orders;
using HotChocolate.Types;

namespace API.GraphQl.Ecommerce.Orders.Types.InputType
{
    public class OrderAddressInput : InputObjectType<OrderAddressModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<OrderAddressModel> descriptor)
        {
            descriptor.Name("OrderAddressInput");

            // === Fields Client MUST Send ===
            // Added AddressTypeId - Client MUST specify if Shipping (1) or Billing (2)
            descriptor.Field(f => f.AddressTypeId).Type<NonNullType<ByteType>>();
            descriptor.Field(f => f.FirstName).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.LastName).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.Email).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.Phone).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.AddressLine1).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.City).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.State).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.PostalCode).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.Country).Type<NonNullType<StringType>>();

            // === Fields Client MAY Send ===
            descriptor.Field(f => f.AddressLine2).Type<StringType>();
            descriptor.Field(f => f.UserAddressId).Type<IdType>(); // Optional link back to user's saved address

            // === Fields Server Sets (IGNORE on input) ===
            descriptor.Ignore(f => f.AddressId);
            descriptor.Ignore(f => f.OrderId);
            descriptor.Ignore(f => f.Order);        // Navigation property
            descriptor.Ignore(f => f.AddressType);  // Navigation property
        }
    }
}