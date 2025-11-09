using Application.Models;
using Application.Models.Ecommerce.Users;

namespace API.GraphQl.Ecommerce.Types.Input
{
    public class EcomUserInput : InputObjectType<UserModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<UserModel> descriptor)
        {
            descriptor.Name("EcomUserInput");
            descriptor.Field(t => t.FirstName)
                .Type<NonNullType<StringType>>()
                .Description("The first name of the user.");
            descriptor.Field(t => t.LastName)
                .Type<NonNullType<StringType>>()
                .Description("The last name of the user.");
            descriptor.Field(t => t.Email)
                .Type<NonNullType<StringType>>()
                .Description("The email address of the user.");
            descriptor.Field(t => t.Password)
                .Type<NonNullType<StringType>>()
                .Description("The password for the user account.");
            descriptor.Field(t => t.PhoneNumber)
                .Type<StringType>()
                .Description("The phone number of the user.");

            descriptor.Field(t => t.AddressId).Ignore();
            descriptor.Field(t => t.IsActive).Ignore();
            descriptor.Field(t => t.CreatedAt).Ignore();
            descriptor.Field(t => t.UpdatedAt).Ignore();



        }
    }
}
