using Application.Models.Ecommerce.Users;
using AutoMapper;
using Core.Entities.Ecommerce.data;
using Core.Entities.Ecommerce.Data;

namespace Application.AutoMapping.Ecommerce.Users
{
    public class AddressMappingProfile : Profile
    {
        public AddressMappingProfile()
        {
            CreateMap<AddressModel, Address>();


            CreateMap<Address, AddressModel>();
               
        }

    }
}
