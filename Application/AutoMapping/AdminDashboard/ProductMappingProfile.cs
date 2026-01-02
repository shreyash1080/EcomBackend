using System;
using Application.Models;
using Application.Models.AdminDashboard;
using Application.Models.Ecommerce;
using AutoMapper;
using Core.Entities.AdminDashboard;
using Core.Entities.Ecommerce;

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
            CreateMap<AvailableOffersModel, AvailableOffers>();
            CreateMap< AvailableOffers, AvailableOffersModel>();
            CreateMap<SearchProduct, SearchProductModel>();
            CreateMap<SearchProductModel, SearchProduct>();

            CreateMap<ProductAttributesModel, ProductAttributes>();
            CreateMap<ProductAttributesModel, ProductAttributes>()
                .ReverseMap();

            CreateMap<DashboardWidget, DashboardWidgetModel>();
            CreateMap<DashboardWidgetModel, DashboardWidget>();
        }
    }
}
