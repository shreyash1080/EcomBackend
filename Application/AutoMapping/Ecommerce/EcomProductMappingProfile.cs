using System;
using Application.Models;
using Application.Models.AdminDashboard;
using Application.Models.Ecommerce;
using AutoMapper;
using Core.Entities.AdminDashboard;

namespace Application.AutoMapping
{
    public class EcomProductMappingProfile : Profile
    {
        public EcomProductMappingProfile()
        {
            // This mapping now correctly targets your 'GetProductImageModel'.
            // It converts the image's byte array to a Base64 string for the API response.
            CreateMap<EcomProductImageEntity, GetProductImageModel>()
                .ForMember(dest => dest.ImageData, opt => opt.MapFrom(src =>
                    src.ImageData != null ? Convert.ToBase64String(src.ImageData) : null));

            // This mapping for the main product remains the same.
            CreateMap<EcomProductEntity, EcomProductModel>()
                .ForMember(dest => dest.ProductImages, opt => opt.MapFrom(src => src.ProductImages));
        }

    }
}
