using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOS.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace E_Commerce.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork unitOfWork1;
        private readonly IMapper mapper1; 
        public ProductService(IUnitOfWork unitOfWork , IMapper mapper )
        {
            unitOfWork1 = unitOfWork;
            mapper1 = mapper; 
        }
        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
            var Brands = await unitOfWork1.GetRepository<ProductBrand, int>().GetAllAsync();
            //productbrand - branddto 

            return mapper1.Map<IEnumerable<BrandDTO>>(Brands); 


        }

        public async Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams)
        {

            var Repo = unitOfWork1.GetRepository<Product, int>(); 
            var Spec = new ProductWithTypeAndBrandSpecification(queryParams); 
            var Products = await Repo .GetAllAsync(Spec);
            var DataToReturn = mapper1.Map<IEnumerable<ProductDTO>>(Products);
            var CountDataToReturn = DataToReturn.Count();
            var CountSpec = new ProductCountSpecification(queryParams); 
            var CountOfAllProducts =await Repo.CountAsync(Spec); 



            return new PaginatedResult<ProductDTO>(queryParams.PageIndex,CountDataToReturn,CountOfAllProducts,DataToReturn); 
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var Types = await unitOfWork1.GetRepository<ProductType, int>().GetAllAsync();

            return mapper1.Map<IEnumerable<TypeDTO>>(Types); 
        }

        public async Task<Result<ProductDTO>> GetProductByIdAsync(int id)
        {

            var Spec = new ProductWithTypeAndBrandSpecification(id);
            var Product = await  unitOfWork1.GetRepository<Product, int>().GetByIdAsync(Spec);
            if (Product == null)
               return Error.NotFound("Product.NotFound",$"Product with {id} is NotFound");
            return mapper1.Map<ProductDTO>(Product); 
            
              
            


           
        }
    }
}
