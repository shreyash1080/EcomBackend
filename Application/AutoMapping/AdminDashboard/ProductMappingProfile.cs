using System;
using Application.Models.AdminDashboard;
using AutoMapper;
using Core.Entities.AdminDashboard;

namespace Application.AutoMapping
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<ProductModel, Product>()
                .ForMember(dest => dest.ImageOfProduct,
                           opt => opt.MapFrom(src => ConvertBase64ToImage(src.ImageOfProduct)));

            CreateMap<Product, ProductModel>()
                .ForMember(dest => dest.ImageOfProduct,
                           opt => opt.MapFrom(src =>
                               src.ImageOfProduct == null
                                   ? null
                                   : $"data:image/png;base64,{Convert.ToBase64String(src.ImageOfProduct)}"));

            CreateMap<UpdateProductModel, Product>()
                .ForMember(dest => dest.ImageOfProduct,
                           opt => opt.MapFrom(src => ConvertBase64ToImage(src.ImageOfProduct)));

            CreateMap<Product, UpdateProductModel>()
                .ForMember(dest => dest.ImageOfProduct,
                           opt => opt.MapFrom(src =>
                               src.ImageOfProduct == null
                                   ? null
                                   : $"data:image/png;base64,{Convert.ToBase64String(src.ImageOfProduct)}"));
        }

        private static byte[]? ConvertBase64ToImage(string? base64String)
        {
            if (string.IsNullOrEmpty(base64String))
                return null;

            // Handle if Base64 string includes data URI prefix
            if (base64String.Contains(","))
                base64String = base64String.Split(',')[1];

            return Convert.FromBase64String(base64String);
        }
    }
}
