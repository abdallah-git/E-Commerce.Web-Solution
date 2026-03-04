using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.Dbcontexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbcontext dbcontext1; 
        public DataInitializer(StoreDbcontext dbcontext )
        {
            dbcontext1 = dbcontext; 
        }


        public async Task IntializeAsync()
        {
           
            try
            {
                var HasProducts = await dbcontext1.Products.AnyAsync();
                var HasBrands = await dbcontext1.productBrands.AnyAsync();
                var HasTypes = await dbcontext1.productTypes.AnyAsync();

                var HasDeliveryMethods = await dbcontext1.Set<DeliveryMethod>().AnyAsync(); 

                if (HasBrands && HasTypes && HasProducts&&HasDeliveryMethods) return; 

                if(!HasBrands)
                {
                   await  SeedDataFromJson<ProductBrand, int>("brands.json", dbcontext1.productBrands); 
                }

                if (!HasTypes)
                {
                    await SeedDataFromJson<ProductType, int>("types.json", dbcontext1.productTypes);
                }


              await dbcontext1.SaveChangesAsync(); 


                if (!HasProducts)
                {
                   await  SeedDataFromJson<Product, int>("products.json", dbcontext1.Products);
                }

                if (!HasDeliveryMethods)
                {
                    await SeedDataFromJson<DeliveryMethod, int>("delivery.json",  dbcontext1.Set<DeliveryMethod>());
                }


                await  dbcontext1.SaveChangesAsync(); 




            }
            catch(Exception ex) 
            {
                Console.WriteLine($"Data seed is failed {ex} "); 
            }




        }



        private async Task SeedDataFromJson<T,Tkey>(string FileName, DbSet<T> dbset) where T : BaseEntity<Tkey>
        {

            //D:\backend engineering\API CATEGORY\E Commerce.Web Solution\E Commerce.Persistence\Data\DataSeed\JSONfiles\brands.json

            var Filepath = @"..\E Commerce.Persistence\Data\DataSeed\JSONfiles\" + FileName; 

            if (!File.Exists(Filepath)) throw new FileNotFoundException($"file {FileName} is not found " ); 

            try
            {
                using var datastreams = File.OpenRead(Filepath);
                var data = await JsonSerializer.DeserializeAsync<List<T>>(datastreams ,  new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                }); 

                if (data is not null)
                {
                  await  dbset.AddRangeAsync(data); 
                }
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Error while reading json file : {ex}");
                return; 
            }


        }


    }
}
