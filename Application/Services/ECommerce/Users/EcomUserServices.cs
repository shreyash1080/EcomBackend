using Application.Interfaces.ECommerce.Users;
using Application.Models.Ecommerce.Users;
using AutoMapper;
using Common.Response;
using Core.Entities.Ecommerce.data;
using Microsoft.Extensions.Logging;

using Microsoft.Extensions.Configuration;

using Core.Interfaces.Ecommerce.Users;
using Core.Interfaces;

namespace Application.Services.ECommerce.Users
{
    public class EcomUserService : IEcomUserServices
    {
        private readonly IEcomUserRepository _ecomRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<EcomUserService> _logger;

        public EcomUserService(IEcomUserRepository ecomUserRepository, IMapper mapper, ILogger<EcomUserService> logger)
        {
            _ecomRepository = ecomUserRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ServiceResponse<AddressModel>> AddAddressAsync(AddressModel address)
        {
            try
            {
                var addressEntity = _mapper.Map<Address>(address);
            
                var createdEntity = await _ecomRepository.AddUserAddressAsync(addressEntity);

                var resultModel = _mapper.Map<AddressModel>(createdEntity);
             
                return new ServiceResponse<AddressModel>
                {
                    Data = resultModel,
                    Message = " Address Added Successfully.",
                    Success = true
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<AddressModel>
                {
                    Data = null,
                    Message = $"An error occurred while adding the address: {ex.Message}",
                    Success = false
                };
            }
        }
       
    }
}
