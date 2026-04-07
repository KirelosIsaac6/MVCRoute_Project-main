using AutoMapper;
using Store.Repositories.BasketRepository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Services.Services.BasketService.Dtos
{
    public class BasketProfile : Profile
    {
        public BasketProfile() 
        {
            CreateMap<BasketItem , BasketItemDto>().ReverseMap();
            CreateMap<CustomerBasket , CustomerBasketDto>().ReverseMap();
        }
    }
}
