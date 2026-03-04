using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProductModule;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Dbcontexts
{
    public class StoreDbcontext : DbContext
    {


        public StoreDbcontext(DbContextOptions<StoreDbcontext> options) : base (options) 
        {

            // get all setting of database and send them to dbcontext and options do that 

            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); 
        }


        #region Dbsets 

        public DbSet<Product> Products { get; set; }


        public DbSet<ProductBrand> productBrands { get; set; }


        public DbSet<ProductType> productTypes { get; set; }




        #endregion








    }
}
