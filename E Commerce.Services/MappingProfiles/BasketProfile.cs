using AutoMapper;
using E_Commerce.Domain.Entities.BascketModule;
using E_Commerce.Shared.DTOS.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    public class BasketProfile : Profile
    {


        public BasketProfile()
        {
            CreateMap<BasketDTO, CustmomerBascket>().ReverseMap();
            CreateMap<BasketItem, BasketItemDTO>().ReverseMap(); 
        }





    }
}
