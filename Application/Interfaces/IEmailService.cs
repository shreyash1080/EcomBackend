using Application.Models.Ecommerce.Orders;
using Core.Entities.Ecommerce;
using Core.Entities.Ecommerce.Data.OrdersDb;

namespace Application.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendOrderConfirmEmailAsync(OrderModel order);
        Task<bool> SendOrderStatusUpdateAsync(OrderModel order, string status);
    }

}
