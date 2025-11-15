using Application.Interfaces.ECommerce.Orders;
using Application.Models.Ecommerce.Orders;
using AutoMapper;
using Common.Response;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using  KafkaProducer.Avro.Generated;
using KafkaProducer.Publisher;
using KafkaProducer.Topic;
using Microsoft.Extensions.Logging;

namespace Application.Services.ECommerce.Orders
{
    public class OrderServices : IOrderServices
    {
        private readonly IOrderRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderServices> _logger;

        public OrderServices(IOrderRepository repository, IMapper mapper, ILogger<OrderServices> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<ServiceResponse<OrderModel>> CreateOrderAsync(OrderModel newOrderModel)
        {
            try
            {
                var orderEntity = _mapper.Map<Order>(newOrderModel);
                orderEntity.TrackingNumber = Guid.NewGuid().ToString();

                orderEntity.OrderStatusId = 1;//Pending
                orderEntity.PaymentStatusId = 1;//Pending will fix this later when payment gateway is integrated
                orderEntity.PaymentMethodId = 1;//Credit Card will fix this later when payment gateway is integrated
                var createdEntity = await _repository.CreateOrderAsync(orderEntity);
               
                var resultModel = _mapper.Map<OrderModel>(createdEntity);
                resultModel.OrderStatus = new OrderStatusTypeModel { OrderStatusId = 1, Name = "Pending" };         //Dev
                resultModel.PaymentStatus = new PaymentStatusTypeModel { PaymentStatusId = 1, Name = "Pending" };  //For Dev
  
                return new ServiceResponse<OrderModel>
                {
                    Data = resultModel,
                    Message = "Order created successfully.",
                    Success = true
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<OrderModel>
                {
                    Data = null,
                    Message = $"An error occurred while creating the order: {ex.Message}",
                    Success = false
                };
            }
        }
        public async Task<ServiceResponse<bool>> UpdateOrderStatusAsync(long orderId, int newOrderStatusId, string changedBy)
        {
            try
            {
                var updatedOrder = await _repository.UpdateOrderStatusAsync(orderId, newOrderStatusId, changedBy);
                return new ServiceResponse<bool>
                {
                    Data = updatedOrder,
                    Message = "Order status updated successfully.",
                    Success = true
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<bool>
                {
                    Data = false,
                    Message = $"An error occurred while updating the order status: {ex.Message}",
                    Success = false
                };
            }
        }
    }
}
