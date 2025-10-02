using Application.Interfaces.ECommerce;
using Application.Models.AdminDashboard;
using Application.Models.Ecommerce;
using AutoMapper;
using Common.Response;
using Core.Entities.AdminDashboard;
using Core.Entities.Ecommerce;
using Core.Interfaces.Ecommerce;
using KafkaProducer.Publisher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ECommerce
{
    public class EcomProductService : IEcomProductService
    {

        private readonly IEcomProductRepository _repository;
        private readonly IMapper _mapper;


        public EcomProductService(IEcomProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }


        public async Task<ServiceResponse<List<EcomProductModel>>> GetEcomProductsAsync(List<string> category, int limit)
        {
            var products = await _repository.GetEcomProductsAsync(
               category,
                limit);

            if (products == null || !products.Any())
            {
                return new ServiceResponse<List<EcomProductModel>>
                {
                    Data = new List<EcomProductModel>(),
                    Message = "No products found for the specified category.",
                    Success = true
                };
            }

            // Map entities → models
            var productModels = _mapper.Map<List<EcomProductModel>>(products);

            return new ServiceResponse<List<EcomProductModel>>
            {
                Data = productModels,
                Message = "Products fetched successfully.",
                Success = true
            };
            
        }
        public async Task<ServiceResponse<EcomProductModel>>  GetEcomProductByIdAsync(int productId)
        {
            var product = await _repository.GetEcomProductByIdAsync(productId);
            if (product == null)
            {
                return new ServiceResponse<EcomProductModel>
                {
                    Data = null,
                    Message = "Product not found.",
                    Success = false
                };
            }
            // Map entity → model
            var productModel = _mapper.Map<EcomProductModel>(product);
            return new ServiceResponse<EcomProductModel>
            {
                Data = productModel,
                Message = "Product fetched successfully.",
                Success = true
            };
        }

        public async Task<ServiceResponse<List<AvailableOffersModel>>> GetAvailableOffers(int productId)
        {
            var offers = await _repository.GetAvailableOffers(productId);
            if (offers == null || !offers.Any())
            {
                return new ServiceResponse<List<AvailableOffersModel>>
                {
                    Data = new List<AvailableOffersModel>(),
                    Message = "No offers found for the specified product.",
                    Success = true
                };
            }
            var offerModels = _mapper.Map<List<AvailableOffersModel>>(offers);
            return new ServiceResponse<List<AvailableOffersModel>>
            {
                Data = offerModels,
                Message = "Offers fetched successfully.",
                Success = true
            };
        }

        public async Task<ServiceResponse<List<SearchProductModel>>> SearchProductAsync(string searchTerm)
        {
            var products = await _repository.SearchProductsAsync(searchTerm);
            if (products == null)
            {
                return new ServiceResponse<List<SearchProductModel>>
                {
                    Data = null,
                    Message = "Item Not Found",
                    Success = false
                };
            }

            var productModels = _mapper.Map<List<SearchProductModel>>(products);
            return new ServiceResponse<List<SearchProductModel>>
            {
                Data = productModels,
                Message = "Item Found",
                Success = true
            };

        }
    }
}
