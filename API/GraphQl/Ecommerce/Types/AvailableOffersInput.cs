namespace API.GraphQl.Ecommerce.Types
{
    public class AvailableOffersInput : InputObjectType
    {
        protected override void Configure(IInputObjectTypeDescriptor descriptor)
        {
            descriptor.Name("AvailableOffersInput");

            descriptor.Field("productId")
                .Type<NonNullType<IntType>>()
                .Description("The Product ID to fetch offers for");
        }
    }
}
