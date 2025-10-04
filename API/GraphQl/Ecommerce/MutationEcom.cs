using Application.Services.AdminDashboard;
using Application.Services.ECommerce.Orders;

namespace API.GraphQl.ECommerce
{
    public class MutationEcom
    {
        private readonly OrderServices _orderServices;
        private readonly UserService _userService;

        public MutationEcom(OrderServices orderServices, UserService userService)
        {
            _orderServices = orderServices;
            _userService = userService;
        }

        // Example mutation method:
        // public async Task<OrderModel> AddOrders(OrderModel orderModel)
        // {
        //     return await _orderServices.AddOrderAsync(orderModel);
        // }
    }
}
