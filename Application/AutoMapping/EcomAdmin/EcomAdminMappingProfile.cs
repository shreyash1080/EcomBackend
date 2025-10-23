using Application.Models;
using Application.Models.AdminDashboard;
using Application.Models.EcomAdmin;
using Application.Models.Ecommerce;
using AutoMapper;
using Core.Entities.AdminDashboard;
using Core.Entities.EcomAdmin;
using Core.Entities.Ecommerce;
using System;

namespace Application.AutoMapping
{
    public class EcomAdminMappingProfile : Profile
    {
        public EcomAdminMappingProfile()
        {
            // CORRECT: Maps from Entity (byte[]) -> Model (string)
            CreateMap<EcomAdminPromotionalContent, EcomAdminPromotionalContentModel>()
                .ForMember(
                    dest => dest.ImageData,
                    opt => opt.MapFrom(src =>
                        src.ImageData != null ? Convert.ToBase64String(src.ImageData) : null)
                );

            // CORRECTED: Maps from Model (string) -> Entity (byte[])
            CreateMap<EcomAdminPromotionalContentModel, EcomAdminPromotionalContent>()
                .ForMember(
                    dest => dest.ImageData,
                    opt => opt.MapFrom(src =>
                        // Use FromBase64String to convert the string back to a byte array
                        src.ImageData != null ? Convert.FromBase64String(src.ImageData) : null)
                );
        }
    }
}