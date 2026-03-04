using AutoMapper;
using E_Commerce.Domain.Entities;
using E_Commerce.Shared.DTOS.ProductDTOs;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    public class ProductPictureUrlResolver : IValueResolver<Product, ProductDTO, string>
    {

        private readonly IConfiguration configuration1; 
        public ProductPictureUrlResolver(IConfiguration configuration)
        {

            configuration1 = configuration; 
        }
        public string Resolve(Product source, ProductDTO destination, string destMember, ResolutionContext context)
        {
        
            if (string.IsNullOrEmpty(source.PictureUrl))
                return string.Empty; 
            

            if (source.PictureUrl.StartsWith("http"))
                return source.PictureUrl;


            var BaseUrl = configuration1.GetSection("URLs")["BaseUrl"];


          
            if (string.IsNullOrEmpty(BaseUrl))
            
                return string.Empty;
            



            var PicUrl = $"{BaseUrl}{source.PictureUrl}";

            return PicUrl; 


        }
    }
}
