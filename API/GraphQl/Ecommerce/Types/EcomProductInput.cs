using Application.Models;
using Application.Models.Ecommerce;

namespace API.GraphQl.Ecommerce.Types
{
    public class EcomProductInput : InputObjectType<EcomProductModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<EcomProductModel> descriptor)
        {
            descriptor.Name("EcomProductInput");

            descriptor.Field(t => t.Category)
                .Type<NonNullType<StringType>>()
                .Description("Catogory Of image");

        }
    }
}
