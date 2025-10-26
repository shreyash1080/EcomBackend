using Application.Interfaces.ECommerce.Orders;
using Application.Models.Ecommerce.Orders;
using AutoMapper;
using Common.Response;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Orders;
using KafkaProducer.Models;
using KafkaProducer.Publisher;
using KafkaProducer.Topic;


namespace Application.Services.ECommerce.Orders
{
    public class OrderServices : IOrderServices
    {


        private readonly IOrderRepository _repository;
        private readonly ITopicPublisher _topicPublisher;
        private readonly IMapper _mapper;




        public OrderServices(IOrderRepository repository, ITopicPublisher topicPublisher, IMapper mapper)
        {
            _repository = repository;
            _topicPublisher = topicPublisher;
            _mapper = mapper;
        }
        public async Task<ServiceResponse<OrderModel>> CreateOrderAsync(OrderModel newOrderModel)
        {
            try
            {
                var orderEntity = _mapper.Map<Order>(newOrderModel);
                orderEntity.OrderDate = DateTime.UtcNow;
                orderEntity.OrderStatusId = 1;
                orderEntity.PaymentStatusId = 1;


                var createdEntity = await _repository.CreateOrderAsync(orderEntity);
               
                var resultModel = _mapper.Map<OrderModel>(createdEntity);
                resultModel.OrderStatus = new OrderStatusTypeModel { OrderStatusId = 1, Name = "Pending" };
                resultModel.PaymentStatus = new PaymentStatusTypeModel { PaymentStatusId = 1, Name = "Pending" };
                //Above are temporary assignments until we fetch from DB with joins.

                // --- Prepare Kafka Message using AutoMapper --- ✨
                var messageKey = new OrderKey(createdEntity.OrderId);
                // Use AutoMapper to map the saved entity to the Kafka event DTO
                var messageValue = _mapper.Map<OrderEvent>(createdEntity);

                bool isPublished = await _topicPublisher.TryPublishMessage(TopicNameEnum.CreateOrderTopic,
                                                                            messageKey,
                                                                            messageValue);

                Console.WriteLine(isPublished ? "✅ Published" : "❌ Failed");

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
