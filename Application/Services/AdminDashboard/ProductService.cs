using Application.Interfaces.AdminDashboard;
using Application.Models;
using Application.Models.AdminDashboard;
using AutoMapper;
using Common.Response;
using Core.Entities.AdminDashboard;
using Core.Entities.Ecommerce;
using Core.Interfaces.AdminDashboard;
using Core.Interfaces.ECommerce.InventoryService;
using KafkaProducer.Publisher;

namespace Application.Services.AdminDashboard
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ITopicPublisher _topicPublisher;
        private readonly IMapper _mapper;
        private readonly IInventoryLockService _inventoryLock;
        private readonly IDashboardRepository _dashboardRepository;



        public ProductService(IProductRepository repository, ITopicPublisher topicPublisher, IMapper mapper, IInventoryLockService inventoryLockService,IDashboardRepository dashboardRepository)
        {
            _repository = repository;
            _topicPublisher = topicPublisher;
            _mapper = mapper;
            _inventoryLock = inventoryLockService;
            _dashboardRepository = dashboardRepository;

        }

        public async Task<List<ProductModel>> GetProductsAsync(int UserId)
        {
            var products = await _repository.GetProductsAsync(UserId);
            var productModels = _mapper.Map<List<ProductModel>>(products);
            return productModels;
        }

        public async Task<ServiceResponse<ProductModel>> AddProductServiceAsync(ProductModel productModel, IEnumerable<ProductAttributesModel>? attributesModel)
        {
            try
            {

                var product = _mapper.Map<Product>(productModel);
                var attributes = _mapper.Map<IEnumerable<ProductAttributes>>(attributesModel);

             
                var productId = await _repository.AddProductAsync(product, attributes);

                if (productId > 0)
                {
                    product.Id = productId;

                    if (productModel.Id.HasValue && productModel.Stock > 0)
                        {
                            // SYNC REDIS WITH NEW STOCK
                            await _inventoryLock.SetInitialStockAsync(productModel.Id.Value, productModel.Stock);
                        }
                    
                    return new ServiceResponse<ProductModel>
                    {
                        Data = _mapper.Map<ProductModel>(product),
                        Message = "Product inserted successfully.",
                        Success = true
                    };
                }

                return new ServiceResponse<ProductModel>
                {
                    Data = null,
                    Message = "Failed to insert product.",
                    Success = false
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<ProductModel>
                {
                    Data = null,
                    Message = $"Failed to insert product. {ex.Message}",
                    Success = false
                };
            }
        }
        public async Task<ServiceResponse<UpdateProductModel>> UpdateProductServiceAsync(UpdateProductModel productModel)
        {
            try
            {
                if (productModel.Id <= 0)
                {
                    return new ServiceResponse<UpdateProductModel>
                    {
                        Success = false,
                        Message = "Product ID is required.",
                        Data = null
                    };
                }

                var product = _mapper.Map<Product>(productModel);

                // Call the repository to update and get the updated product
                var updatedProduct = await _repository.UpdateProductRepositoryAsync(_mapper.Map<Product>(productModel));

                if (updatedProduct != null && updatedProduct.Id.HasValue && updatedProduct.Stock.HasValue)
                {
                    // SYNC REDIS WITH NEW STOCK
                    await _inventoryLock.SetInitialStockAsync(updatedProduct.Id.Value, updatedProduct.Stock.Value);
                }

                if (updatedProduct == null)
                {
                    return new ServiceResponse<UpdateProductModel>
                    {
                        Success = false,
                        Message = "Product not found or update failed.",
                        Data = null
                    };
                }

                return new ServiceResponse<UpdateProductModel>
                {
                    Success = true,
                    Message = "Product updated successfully.",
                    Data = _mapper.Map<UpdateProductModel>(updatedProduct)
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<UpdateProductModel>
                {
                    Success = false,
                    Message = $"Failed to update product: {ex.Message}",
                    Data = null
                };
            }
        }



        // Service Layer
        public async Task<ServiceResponse<string>> DeleteProductServiceAsync(int productId)
        {
            try
            {
                if (productId == null)
                {
                    return new ServiceResponse<string>
                    {
                        Success = true,
                        Message = $"Product with Id {productId} not exists",
                        Data = null
                    };
                }

                // Delete the product using the repository
                //Only delete if satiesfies conditions like no pending orders etc can be handled in repository

                var deletedProduct = await _repository.DeleteProductAsync(productId);

                if (deletedProduct == null)
                {
                    return new ServiceResponse<string>
                    {
                        Success = false,
                        Message = "Product not found or already deleted.",
                        Data = null
                    };
                }


                // Return success response
                return new ServiceResponse<string>
                {
                    Success = true,
                    Message = $"Product '{deletedProduct.Name}' deleted successfully.",
                    Data = deletedProduct.Id.ToString()
                };
            }
            catch (Exception ex)
            {

                // Return error response
                return new ServiceResponse<string>
                {
                    Success = false,
                    Message = $"Failed to delete product: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task<ServiceResponse<ProductImage>> UploadProductImageServiceAsync(ProductImageModel model)
        {
            try
            {
                var productImage = _mapper.Map<ProductImage>(model);
                var addedImage = await _repository.AddProductImageAsync(productImage);

                return new ServiceResponse<ProductImage>
                {
                    Success = true,
                    Message = "Product image uploaded successfully.",
                    Data = addedImage
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<ProductImage>
                {
                    Success = false,
                    Message = $"Failed to upload product image: {ex.Message}",
                    Data = null
                };
            }
        }



        public async Task<ServiceResponse<List<DashboardWidgetModel>>> GetDashboardLayoutServiceAsync()
        {
            try
            {
                // 1. Call the Repository Method
                var widgets = await _dashboardRepository.GetDashboardLayoutAsync();

                var mappedWidgets = _mapper.Map<List<DashboardWidgetModel>>(widgets);

                // 2. Handle empty results (Optional but good practice)
                if (widgets == null || widgets.Count == 0)
                {
                    return new ServiceResponse<List<DashboardWidgetModel>>
                    {
                        Success = true,
                        Message = "No active widgets found for the dashboard.",
                        Data = new List<DashboardWidgetModel>()
                    };
                }

                // 3. Return Success Response with Data
                return new ServiceResponse<List<DashboardWidgetModel>>
                {
                    Success = true,
                    Message = "Dashboard layout loaded successfully.",
                    Data = mappedWidgets
                };
            }
            catch (Exception ex)
            {
                // 4. Log and Return Error Response
                return new ServiceResponse<List<DashboardWidgetModel>>
                {
                    Success = false,
                    Message = $"Failed to load dashboard: {ex.Message}",
                    Data = null
                };
            }
        }
        }
}
