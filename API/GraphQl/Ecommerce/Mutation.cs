using Application.Services.AdminDashboard;
using Application.Services.ECommerce.Orders;

namespace API.GraphQl.ECommerce
{
    public class Mutation
    {
        private readonly OrderServices _orderServices;
        private readonly UserService _userService;
        public Mutation(OrderServices orderServices, UserService userService)// // Inject ProductService in constructor
        {
            _orderServices = orderServices;
            _userService = userService;
        }

        //public async Task<OrderModel> AddOrders(OrderServices orderModel, [Service] OrderServices orderService)
        //{
        //    return await orderService.AddOrderAsync(orderModel);
        //}
    }
}
