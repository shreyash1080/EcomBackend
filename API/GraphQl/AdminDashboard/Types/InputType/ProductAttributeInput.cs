using Application.Models.AdminDashboard;

namespace API.GraphQl.AdminDashboard.Types.InputType
{
    public class ProductAttributeInputType : InputObjectType<ProductAttributesModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ProductAttributesModel> descriptor)
        {
            descriptor.Name("ProductAttributeInput");

            descriptor.Field(t => t.AttributeName)
                .Type<NonNullType<StringType>>();

            descriptor.Field(t => t.AttributeValue)
                .Type<NonNullType<StringType>>();

            descriptor.Ignore(t => t.Id);
            descriptor.Ignore(t => t.ProductId);
        }
    }
}
