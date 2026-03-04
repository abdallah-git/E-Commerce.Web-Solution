using AutoMapper;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Shared.DTOS.OrderDTOs;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemDTO, string>
    {
        private readonly IConfiguration configuration;
        public OrderItemPictureUrlResolver(IConfiguration configuration )
        {
            this.configuration = configuration; 
        }
        public string Resolve(OrderItem source, OrderItemDTO destination, string destMember, ResolutionContext context)
        {

            if (string.IsNullOrEmpty(source.Product.PictureUrl)) return string.Empty;
            if (source.Product.PictureUrl.StartsWith("http")) return source.Product.PictureUrl;

            var BaseUrl = configuration.GetSection("URLs")["BaseUrl"];



            if (string.IsNullOrEmpty(BaseUrl))
            {
                return string.Empty;
            }



            var PicUrl = $"{BaseUrl}{source.Product.PictureUrl}";

            return PicUrl;




        }

    }
}
