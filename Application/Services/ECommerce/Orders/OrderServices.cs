using Application.Interfaces;
using Application.Interfaces.ECommerce.Orders;
using Application.Models.Ecommerce.Orders;
using AutoMapper;
using Common.Response;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces;
using Core.Interfaces.Ecommerce.Orders;
using Core.Interfaces.ECommerce.InventoryService;
using HotChocolate.Types;
using KafkaProducer.Avro.Generated; 
using KafkaProducer.Topic;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SendGrid;
using SendGrid.Helpers.Mail;
using StackExchange.Redis;
using System;
using System.CodeDom.Compiler;
using System.IO;
using System.IO.Pipelines;
using static Application.Models.Enums.Enums;
using static HotChocolate.ErrorCodes;
using Order = Core.Entities.Ecommerce.Data.OrdersDb.Order;

namespace Application.Services.ECommerce.Orders
{
    public class OrderServices : IOrderServices
    {
        private readonly IOrderRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderServices> _logger;
        private readonly IInventoryLockService _inventoryLock; // The RedLock Service
        private readonly IDatabase _redisDb; // Used ONLY for seeding cache misses
        private readonly IEmailService _emailService;

        public OrderServices(IOrderRepository repository,IMapper mapper,ILogger<OrderServices> logger,IInventoryLockService inventoryLock,IConnectionMultiplexer redisMux, IEmailService emailService)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
            _inventoryLock = inventoryLock;
            _redisDb = redisMux.GetDatabase();
            _emailService = emailService;
        }

        public async Task<ServiceResponse<OrderModel>> CreateOrderAsync(OrderModel newOrderModel)
        {
            // 1. Prepare the Data Structure for Locking (Dict<ProductId, Quantity>)
            var itemsToLock = newOrderModel.OrderItems.ToDictionary(
                x => x.ProductId.ToString(),
                x => x.Quantity
            );

            try
            {
                // --- STEP A: REDIS SEEDING (Cache Miss Pattern) ---
                // Before we lock, we must ensure Redis knows about these products.
                // If a key is missing, RedLock might behave unexpectedly or we can't check stock.
                foreach (var item in itemsToLock)
                {
                    string redisKey = $"product:{item.Key}:stock";

                    // "Lazy Loading": If Redis doesn't have the key, go get it from SQL.
                    if (!await _redisDb.KeyExistsAsync(redisKey))
                    {
                        _logger.LogInformation($"Redis Key missing for {item.Key}. Fetching from database...");

                        // Fetch strictly from Database
                        int realStock = await _repository.GetStockQuantityAsync(long.Parse(item.Key));

                        // Seed Redis (24h expiry to keep it fresh but persistent during the day)
                        await _redisDb.StringSetAsync(redisKey, realStock, TimeSpan.FromHours(24));
                    }
                }

                // --- STEP B: ATOMIC BULK LOCK (RedLock) ---
                // This tries to lock ALL items. If successful, it decrements stock.
                // If it returns true, we "physically" hold the inventory.
                bool isReserved = await _inventoryLock.TryReserveBulkStockAsync(itemsToLock);

                if (!isReserved)
                {
                    return new ServiceResponse<OrderModel>
                    {
                        Success = false,
                        Message = $"Something went wrong. We are placing your order again..",
                        Data = null
                    };
                }

                // --- STEP C: PREPARE SQL DATA ---
                var orderEntity = _mapper.Map<Order>(newOrderModel);
                orderEntity.TrackingNumber = Guid.NewGuid().ToString();
                orderEntity.OrderStatusId = 1; // Pending
                orderEntity.PaymentStatusId = 1; // Pending
                orderEntity.PaymentMethodId = 1; // e.g. Credit Card

                // Prepare the Outbox Event (Service Logic)
                var orderPayload = MapToAvroPayload(orderEntity);
                string payloadJson = JsonConvert.SerializeObject(orderPayload);

                var outboxEvent = new OutboxEvent
                {
                    EventId = Guid.NewGuid(),
                    AggregateType = "Order",
                    AggregateId = "0", // Will be replaced by Repo with real ID
                    EventType = "OrderCreated",
                    Payload = payloadJson,
                    Topic = TopicNameEnum.CreateOrderTopic.GetEnumDescription(),
                    PartitionKey = "0",
                    CreatedAt = DateTime.UtcNow
                };

                // --- STEP D: SAVE TO DB (The Transaction) ---
                // This saves Order + Outbox in one SQL Transaction
                var createdEntity = await _repository.CreateOrderWithOutboxAsync(orderEntity, outboxEvent);

                // --- STEP E: RESPONSE ---
                var resultModel = _mapper.Map<OrderModel>(createdEntity);
                // Manually map status names since Entity might only have IDs loaded
                resultModel.OrderStatus = new OrderStatusTypeModel { OrderStatusId = 1, Name = "Pending" };
                resultModel.PaymentStatus = new PaymentStatusTypeModel { PaymentStatusId = 1, Name = "Pending" };


                _emailService.SendOrderConfirmEmailAsync(resultModel);

                return new ServiceResponse<OrderModel>
                {
                    Data = resultModel,
                    Message = "Order placed successfully.",
                    Success = true
                };
            }
            catch (Exception ex)
            {
                // --- CRITICAL ROLLBACK ---
                // If SQL crashed (db down, timeout, constraints), we MUST undo the Redis change.
                // Otherwise, stock is lost forever.
                _logger.LogError(ex, "SQL Save failed. Releasing Redis Stock.");

                await _inventoryLock.ReleaseBulkStockAsync(itemsToLock);

                return new ServiceResponse<OrderModel>
                {
                    Data = null,
                    Message = "An error occurred while creating the order. Please try again.",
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
                    Message = $"An error occurred while updating the order status.",
                    Success = false
                };
            }
        }


       public async Task<ServiceResponse<IEnumerable<OrderModel>>> GetOrdersBySeller(int sellerId)
        {
         int[] ActiveStatuses = new[] { 1, 2, 3 };

        var results = await _repository.GetOrdersBySeller(sellerId, ActiveStatuses);
            var resultModel = _mapper.Map<IEnumerable<OrderModel>>(results);
            return new ServiceResponse<IEnumerable<OrderModel>>
            {
                Data = resultModel,
                Message = "Orders retrieved successfully.",
                Success = true  
            };
        }

        public async Task<ServiceResponse<bool>> UpdateOrderStatus(long orderId, byte orderStatusId)
        {
            try
            {
                var result = await _repository.UpdateOrderStatus(orderId, orderStatusId);

                if (!result)
                {
                    return new ServiceResponse<bool>
                    {
                        Data = false,
                        Message = "Failed to update order status.",
                        Success = false
                    };
                }

                var orderEntity = await _repository.GetOrderByIdAsync(orderId);
                var orderModel = _mapper.Map<OrderModel>(orderEntity);


                var statusName = Enum.GetName(typeof(OrderStatusTypeEnum), orderStatusId);
                if (orderEntity != null && !string.IsNullOrEmpty(statusName))
                {
                    await _emailService.SendOrderStatusUpdateAsync(orderModel, statusName);
                    _logger.LogInformation($"Status update email ({statusName}) sent for Order #{orderId}");
                }

               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send status update email.");
            }
            return new ServiceResponse<bool>
            {
                Data = true,
                Message = "Status Updated Successfully.",
                Success = true,
            };
        }


        public async Task<ServiceResponse<List<OrderDetailsResponse>>> GetOrderDetailsByUserId(long userId)
        {
            var (orders, items, addresses) =
                await _repository.GetOrdersWithDetailsAsync(userId);

            var response = orders.Select(o => new OrderDetailsResponse
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                OrderDate = o.OrderDate,
                OrderStatusId = o.OrderStatusId,
                PaymentStatusId = o.PaymentStatusId,
                ShippingAmount = o.ShippingAmount,
                ShippingMethod = o.ShippingMethod,

                Items = items
                    .Where(i => i.OrderId == o.OrderId)
                    .Select(i => new OrderItemResponse
                    {
                        OrderItemId = i.OrderItemId,
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,

                        ProductName = i.Name,
                        Description = i.Description,
                        Category = i.Category,
                        Supplier = i.Supplier,

                        ImageBase64 = i.ImageBase64,
                        MimeType = i.MimeType
                    })
                    .ToList(),

                Address = addresses
                    .Where(a => a.OrderId == o.OrderId)
                    .Select(a => new OrderAddressModel
                    {
                        AddressId = a.AddressId,
                        FirstName = a.FirstName,
                        LastName = a.LastName,
                        Email = a.Email,
                        Phone = a.Phone,
                        AddressLine1 = a.AddressLine1,
                        AddressLine2 = a.AddressLine2,
                        City = a.City,
                        State = a.State,
                        PostalCode = a.PostalCode
                    })
                    .FirstOrDefault()
            }).ToList();

            return new ServiceResponse<List<OrderDetailsResponse>>
            {
                Data = response,
                Message = "Order details retrieved.",
                Success = true
            };
        }

        public async Task<ServiceResponse<bool>> AddProductRatingAsync(ProductReviewModel reviewModel)
        {
            var response = new ServiceResponse<bool>();

            try
            {
                var reviewEntity = _mapper.Map<ProductReview>(reviewModel);

                if (reviewModel.ReviewImages != null && reviewModel.ReviewImages.Count > 0)
                {
                    reviewEntity.ReviewImages = new List<ReviewImage>();

                    foreach (var imgModel in reviewModel.ReviewImages)
                    {
                        reviewEntity.ReviewImages.Add(new ReviewImage
                        {
                            ImageData = imgModel.ImageData,
                            MimeType = imgModel.MimeType
                        });
                    }
                }

                var res = await _repository.AddProductRatingAsync(reviewEntity);


                response.Data = res;
                response.Success = true;
                response.Message = "Review submitted successfully";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }
        private OrderEvent MapToAvroPayload(Order newOrder)
                {
                    return new OrderEvent
                    {
                        OrderId = 0, // Placeholder
                        CustomerId = newOrder.CustomerId,
                        OrderDate = DateTime.UtcNow.ToString("o"),
                        GrandTotal = (double)newOrder.OrderItems.Sum(x => x.UnitPrice * x.Quantity),
                        Items = newOrder.OrderItems?.Select(i => new OrderItemDetail
                        {
                            ProductId = i.ProductId,
                            Quantity = i.Quantity,
                            UnitPrice = (double)i.UnitPrice
                        }).ToList() ?? new List<OrderItemDetail>(),
                        ShippingAddress = newOrder.OrderAddresses?.Select(a => new ShippingAddressInfo
                        {
                            FirstName = a.FirstName,
                            LastName = a.LastName,
                            Email = a.Email,
                            Phone = a.Phone,
                            AddressLine1 = a.AddressLine1,
                            City = a.City,
                            State = a.State,
                            PostalCode = a.PostalCode,
                            Country = a.Country
                        }).FirstOrDefault()
                    };
                }
    }
}