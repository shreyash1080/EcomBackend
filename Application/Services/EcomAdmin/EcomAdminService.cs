

using Application.Interfaces.EcomAdmin;
using Application.Models.EcomAdmin;
using Application.Models.Ecommerce;
using AutoMapper;
using Common.Response;
using Core.Interfaces.EcomAdmin;

namespace Application.Services.ECommerce
{
    public class EcomAdminService : IEcomAdminService
    {

        private readonly IEcomAdminRepository _repository;
        private readonly IMapper _mapper;


        public EcomAdminService(IEcomAdminRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<List<EcomAdminPromotionalContentModel>>> GetEcomAdminPromotionalContentsAsync(string DisplayLocation)
        {
            try
            {
                var contents = await _repository.GetEcomAdminPromotionalContentsAsync(
              DisplayLocation);


                if (contents == null || !contents.Any())
                {
                    return new ServiceResponse<List<EcomAdminPromotionalContentModel>>
                    {
                        Data = null,
                        Message = "No promotional content found for the specified location.",
                        Success = true
                    };
                }
                // Map entities → models
                var contentModels = _mapper.Map<List<EcomAdminPromotionalContentModel>>(contents);
                return new ServiceResponse<List<EcomAdminPromotionalContentModel>>
                {
                    Data = contentModels,
                    Message = "Promotional content fetched successfully.",
                    Success = true
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<EcomAdminPromotionalContentModel>>
                {
                    Data = null,
                    Message = $"An error occurred: {ex.Message}",
                    Success = false
                };
            }
        }
    }
}
