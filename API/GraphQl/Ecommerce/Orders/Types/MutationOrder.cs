using API.GraphQl.Ecommerce.Orders.Types.InputType;
using Application.Interfaces.ECommerce.Orders;
using Application.Models.Ecommerce.Orders;
using Application.Services.ECommerce.Orders;
using Common.Response; // Import the input type
// ... other usings

namespace API.GraphQl.Ecommerce.Orders.Types
{
    [ExtendObjectType(Name = "Mutation")]
    public class MutationOrder
    {

        public async Task<ServiceResponse<OrderModel>> CreateOrderAsync(
              OrderModel orderInput,
              [Service] IOrderServices orderServices) // <-- This is the fix
        {
            // Now you are using the correctly-scoped service
            return await orderServices.CreateOrderAsync(orderInput);
        }
    }
}