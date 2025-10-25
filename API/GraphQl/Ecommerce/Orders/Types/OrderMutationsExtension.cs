using Application.Models.Ecommerce.Orders;
using Application.Services.ECommerce.Orders;
using Common.Response;
using HotChocolate.Types;

namespace API.GraphQl.Ecommerce.Orders.Types
{
    // 1. Inherit from ObjectTypeExtension
    [ExtendObjectType(Name = "Mutation")] // Link to the root Mutation type
    public class OrderMutationsExtension
    {
       
        public async Task<ServiceResponse<OrderModel>> CreateOrderAsync(
            OrderModel orderInput,
            [Service] OrderServices orderServices) // Inject the service directly
        {

            return await orderServices.CreateOrderAsync(orderInput);
        }
    }
}