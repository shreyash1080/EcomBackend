using Application.Models.Ecommerce.Orders;
using Common.Response;
using Core.Entities.Ecommerce.Data.OrdersDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.ECommerce.Orders
{
    public interface IOrderServices
    {
        //Task<VwOrderSummary> GetOrderSummaryAsync(long orderId);


        //Task<IEnumerable<VwOrderSummary>> GetOrdersForCustomerAsync(long customerId);

        Task<ServiceResponse<IEnumerable<OrderModel>>> GetOrdersBySeller(int sellerId);
        Task<ServiceResponse<OrderModel>> CreateOrderAsync(OrderModel newOrderModel);

        Task<ServiceResponse<bool>> UpdateOrderStatusAsync(long orderId, int newOrderStatusId, string changedBy);
        Task<ServiceResponse<bool>> UpdateOrderStatus(long orderId, byte orderStatusId);

        Task<ServiceResponse<List<OrderDetailsResponse>>> GetOrderDetailsByUserId(long userId);
        Task<ServiceResponse<bool>> AddProductRatingAsync(ProductReviewModel reviewModel);
    }
}
