using Application.Models.Ecommerce.Users;

namespace API.GraphQl.Ecommerce.Types
{
    public class AddressInput : InputObjectType<AddressModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<AddressModel> descriptor)
        {
            descriptor.Name("AddressInput");

            descriptor.Field(t => t.AddressId).Ignore();

            descriptor.Field(t => t.OrderId)
                .Type<NonNullType<IdType>>()
                .Description("The ID of the order associated with this address.");

            descriptor.Field(t => t.UserId)
                .Type<NonNullType<IdType>>()
                .Description("The ID of the user associated with this address.");

            descriptor.Field(t => t.FirstName)
                .Type<NonNullType<StringType>>()
                .Description("The first name of the user.");

            descriptor.Field(t => t.LastName)
                .Type<NonNullType<StringType>>()
                .Description("The last name of the user.");

            descriptor.Field(t => t.Email)
                .Type<NonNullType<StringType>>()
                .Description("The email address of the user.");

            descriptor.Field(t => t.Phone)
                .Type<NonNullType<StringType>>()
                .Description("The phone number of the user.");

            descriptor.Field(t => t.AddressLine1)
                .Type<NonNullType<StringType>>()
                .Description("Primary address line.");

            descriptor.Field(t => t.AddressLine2)
                .Type<StringType>()
                .Description("Secondary address line (optional).");

            descriptor.Field(t => t.City)
                .Type<NonNullType<StringType>>()
                .Description("City of the address.");

            descriptor.Field(t => t.State)
                .Type<NonNullType<StringType>>()
                .Description("State of the address.");

            descriptor.Field(t => t.PostalCode)
                .Type<NonNullType<StringType>>()
                .Description("Postal code.");

            descriptor.Field(t => t.Country)
                .Type<StringType>()
                .Description("Country (optional).");
        }
    }
}
