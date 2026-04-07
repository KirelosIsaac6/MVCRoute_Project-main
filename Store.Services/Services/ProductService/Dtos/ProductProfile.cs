using AutoMapper;
using Microsoft.Data.SqlClient;
using Store.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Store.Services.Services.ProductService.Dtos
{
    public class ProductProfile : Profile
    {
        public ProductProfile() {
            CreateMap<Product, ProductDetailsDto>()
                .ForMember(dist => dist.BrandName, option => option.MapFrom(src => src.Brand.Name))
                .ForMember(dist => dist.TypeName, option => option.MapFrom(src => src.Type.Name))
                .ForMember((dist => dist.PictureUrl) , option => option.MapFrom<ProductUrlResolver>())
                .ReverseMap();

            CreateMap<ProductBrand, BrandTypeDetailsDto>().ReverseMap();
            CreateMap<ProductType, BrandTypeDetailsDto>().ReverseMap();
        }
    }
}
