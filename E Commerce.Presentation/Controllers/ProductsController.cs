using E_Commerce.Presentation.Attributes;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.DTOS.ProductDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    
    public class ProductsController : ApiBaseController
    {

        private readonly IProductService productService1; 
        public ProductsController(IProductService productService )
        {
            productService1 = productService; 
            
        }

        
        [HttpGet]
        [RedisCashe]
       
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProducts ([FromQuery]ProductQueryParams queryParams)
        {
            var Products = await productService1.GetAllProductsAsync(queryParams);
            return Ok(Products); 
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTO>> GetProduct (int id )
        {
    
                var Product = await productService1.GetProductByIdAsync(id);
                  return HandleResult<ProductDTO>(Product); 
         }
        


        [HttpGet("brands")]
        // Get : baseurl/api/products/brands
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrands()
        {
            var Brands = await productService1.GetAllBrandsAsync();
            return Ok(Brands);
        }


        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAlltypes()
        {
            var Types = await productService1.GetAllTypesAsync();
            return Ok(Types);
        }







    }
}
