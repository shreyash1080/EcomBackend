using Application.Models.Ecommerce.Reviews;
using AutoMapper;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.ReadOnlyModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.AutoMapping.Ecommerce.Reviews
{
    public class ProductReviewMappingProfile : Profile
    {
        public ProductReviewMappingProfile() {

            CreateMap<ReviewImage, ReviewImageModel>();
            CreateMap<ReviewImageModel, ReviewImage>();

            CreateMap<ProductReviewReadModel, ProductReviewDto>()
                           .ForMember(dest => dest.ReviewId, opt => opt.MapFrom(src => src.ReviewId))
                           .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
                           .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                           .ForMember(dest => dest.ReviewDescription, opt => opt.MapFrom(src => src.ReviewDescription))
                           .ForMember(dest => dest.ReviewDate, opt => opt.MapFrom(src => src.CreatedDate))
                           .ForMember(dest => dest.RatingValue, opt => opt.MapFrom(src => src.RatingValue))
                           .ForMember(
                               dest => dest.ReviewerName,
                               opt => opt.MapFrom(src =>
                                   $"{src.FirstName} {src.LastName}".Trim()
                               )
                           );
        }


    }
}
