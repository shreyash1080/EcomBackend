using API.GraphQl.Ecommerce.Orders.Types.InputType;
using Application.Models.Ecommerce.Orders;
using Application.Services.ECommerce.Orders;
using Common.Response; // Import the input type
// ... other usings

namespace API.GraphQl.Ecommerce.Orders.Types
{
    [ExtendObjectType(Name = "Mutation")]
    public class MutationOrder
    {
        private readonly OrderServices _orderServices;

        public MutationOrder(OrderServices orderServices)
        {
            _orderServices = orderServices;
        }

        public async Task<ServiceResponse<OrderModel>> CreateOrderAsync(OrderModel orderInput)
        {

            return await _orderServices.CreateOrderAsync(orderInput);
        }
    }
}