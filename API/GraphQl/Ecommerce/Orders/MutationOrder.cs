using API.GraphQl.Ecommerce.Orders.Types.InputType;
using Application.Interfaces.AdminDashboard;
using Application.Interfaces.ECommerce.Orders;
using Application.Interfaces.ECommerce.Reviews;
using Application.Models;
using Application.Models.Ecommerce.Orders;
using Application.Models.Ecommerce.Reviews;
using Application.Services.ECommerce.Orders;
using Common.Response;
using Core.Entities.Ecommerce.Data.OrdersDb; // Import the input type
// ... other usings

namespace API.GraphQl.Ecommerce.Orders
{
    [ExtendObjectType(Name = "Mutation")]
    public class MutationOrder
    {

        public async Task<ServiceResponse<OrderModel>> CreateOrderAsync(
              OrderModel orderInput,
              [Service] IOrderServices orderServices) 
        {
            return await orderServices.CreateOrderAsync(orderInput);
        }

        public async Task<ServiceResponse<bool>> AddReviewAsync(
         ProductReviewModel productReview, 
          IEnumerable<IFile> files,   
         [Service] IReviewServices reviewService)
        {
            productReview.ReviewImages = new List<ReviewImageModel>();

            if (files != null)
            {
                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        using var memoryStream = new MemoryStream();
                        await file.CopyToAsync(memoryStream);
                        productReview.ReviewImages.Add(new ReviewImageModel
                        {
                            ImageData = memoryStream.ToArray(), 
                            MimeType = file.ContentType      
                        });
                    }
                }
            }

            return await reviewService.AddProductRatingAsync(productReview);

        }




    }
}