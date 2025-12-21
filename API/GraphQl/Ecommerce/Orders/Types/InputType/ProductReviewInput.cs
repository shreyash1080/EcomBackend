using Application.Models.Ecommerce.Reviews;
using HotChocolate.Types;

namespace API.GraphQl.Ecommerce.Orders.Types.InputType
{
    public class ProductReviewInput : InputObjectType<ProductReviewModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ProductReviewModel> descriptor)
        {
            descriptor.Name("ProductReviewInput");

            descriptor.Field(f => f.ProductId).Type<NonNullType<IdType>>();
            descriptor.Field(f => f.UserId).Type<NonNullType<IdType>>();
            descriptor.Field(f => f.OrderItemId).Type<IdType>();
            descriptor.Field(f => f.Title).Type<NonNullType<StringType>>();
            descriptor.Field(f => f.ReviewDescription).Type<StringType>();
            descriptor.Field(f => f.RatingValue).Type<NonNullType<ByteType>>();
             descriptor.Field(f => f.CreatedDate).Type<DateTimeType>();
            descriptor.Field(f => f.IsApproved).Type<BooleanType>();

            descriptor.Field(f => f.ReviewImages).Type<ListType<NonNullType<ReviewImageInputType>>>();

            //descriptor.Ignore(f => f.OrderItem.Order);
            descriptor.Ignore(f => f.ReviewId);
            descriptor.Ignore(f => f.OrderItem);
        }
    }

    public class ReviewImageInputType : InputObjectType<ReviewImageModel>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ReviewImageModel> descriptor)
        {
            descriptor.Name("ReviewImageInput");
            descriptor.Field(f => f.ImageId).Type<IdType>();
            descriptor.Field(f => f.ReviewId).Type<IdType>();
            descriptor.Field(f => f.ImageData).Type<NonNullType<ByteArrayType>>();
            descriptor.Field(f => f.MimeType).Type<NonNullType<StringType>>();

            descriptor.Ignore(f => f.productReviewModel);
        }
    }


}
