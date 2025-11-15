
namespace API.GraphQl.Ecommerce.Types.Input
{
    public class EcomUserIdInput : InputObjectType<long>
    {
        protected override void Configure(IInputObjectTypeDescriptor<long> descriptor)
        {
            descriptor.Name("EcomUserInput");
           
            descriptor.Field("UserId")
                      .Type<NonNullType<IdType>>()
                      .Description("The unique identifier of the e-commerce user.");



        }
    }
}
