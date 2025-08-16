using System;
using Application.Models;
using Application.Models.AdminDashboard;
using AutoMapper;
using Core.Entities.AdminDashboard;

namespace Application.AutoMapping
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<ProductModel, Product>();
            CreateMap<Product, ProductModel>();
            CreateMap<UpdateProductModel, Product>();
            CreateMap<Product, UpdateProductModel>();
            CreateMap<ProductImage, ProductImageModel>();
            CreateMap<ProductImageModel, ProductImage>();
       
        }
    }
}
