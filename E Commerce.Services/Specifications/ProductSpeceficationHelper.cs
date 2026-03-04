using E_Commerce.Domain.Entities;
using E_Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications
{
    public static class ProductSpeceficationHelper
    {
        public static Expression<Func<Product,bool>> GetProductCriteria(ProductQueryParams queryParams)
        {
            return p => (!queryParams.brandId.HasValue || p.BrandId == queryParams.brandId.Value)
                   && (!queryParams.typeId.HasValue || p.TypeId == queryParams.typeId.Value)
                   && (string.IsNullOrEmpty(queryParams.search) || p.Name.ToLower().Contains(queryParams.search.ToLower()));
        }

    }
}
