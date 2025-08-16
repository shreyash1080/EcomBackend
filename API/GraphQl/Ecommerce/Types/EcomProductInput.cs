using Application.Models;
using Application.Models.Ecommerce;

namespace API.GraphQl.Ecommerce.Types
{
    public class EcomProductInput : InputObjectType<EcomProductModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<EcomProductModel> descriptor)
        {
            descriptor.Name("AddProductImageInput");

            descriptor.Field(t => t.IsAvailable)
                .Type<NonNullType<BooleanType>>()
                .Description("Product is avaialable");

            descriptor.Field(t => t.Category)
                .Type<NonNullType<StringType>>()
                .Description("Catogory Of image");

            // ImageData is binary and typically passed as IFile, so usually not part of input type fields.
            // But if you want to include it as Base64 string or something else, you could add a field here.
        }
    }
}
