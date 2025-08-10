using API.GraphQl.AdminDashboard.Types;
using Application.Models.AdminDashboard;
using HotChocolate.Types;

namespace API.GraphQl.AdminDashboard.Types.InputType
{
    // Input type for uploading product images metadata (except the actual file, which comes as IFile)
    public class AddProductImageInputType : InputObjectType<ProductImageModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ProductImageModel> descriptor)
        {
            descriptor.Name("AddProductImageInput");

            descriptor.Field(t => t.ProductId)
                .Type<NonNullType<IntType>>()
                .Description("The ID of the product to which this image belongs.");

            descriptor.Field(t => t.MimeType)
                .Type<NonNullType<StringType>>()
                .Description("The MIME type of the image, e.g. image/png.");

            // ImageData is binary and typically passed as IFile, so usually not part of input type fields.
            // But if you want to include it as Base64 string or something else, you could add a field here.
        }
    }
}
