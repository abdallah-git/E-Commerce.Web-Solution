using E_Commerce.Domain.Entities;
using E_Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications
{
    internal class ProductWithTypeAndBrandSpecification : BaseSpecifications<Product,int>
    {

       


        public ProductWithTypeAndBrandSpecification(int id ) : base(p=>p.Id == id)
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }
        public ProductWithTypeAndBrandSpecification(ProductQueryParams queryParams )
            :base(ProductSpeceficationHelper.GetProductCriteria(queryParams))


        {
            AddInclude(p=>p.ProductType);
            AddInclude(p => p.ProductBrand); 

            switch (queryParams.Sort)
            {

                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;

                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;


                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Name);
                    break;

                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Name);
                    break;






            }



            ApplyPagination(queryParams.PageSize , queryParams.PageIndex);
        }




    }
}
