using AutoMapper;
using AutoMapper.Configuration.Conventions;
using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Shared.DTOS.OrderDTOs;

namespace E_Commerce.Services.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {



            CreateMap<AddressDTO, OrderAddress>().ReverseMap();
            CreateMap<Order, OrderToReturnDTO>()
                .ForMember(dest => dest.DeliveryMethod, o => o.MapFrom(src => src.DeliveryMethod.ShortName))
                .ForMember(dest => dest.OrderStatus, o => o.MapFrom(src => src.Status.ToString()));


            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(dest => dest.ProductName, o => o.MapFrom(src=>src.Product.ProductName))
                .ForMember(dest => dest.PictureUrl, o => o.MapFrom<OrderItemPictureUrlResolver>());


            CreateMap<DeliveryMethod, DeliveryMethodDTO>(); 
                

        }
    }
}