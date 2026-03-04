
using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DataSeed;
using E_Commerce.Persistence.Data.Dbcontexts;
using E_Commerce.Persistence.IdentityData.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace E_Commerce.Web.Extentions
{
    public static class WebApplicationRegesteration
    {

        public static async Task<WebApplication> DataBaseMigrateAsync (this WebApplication app )
        {
          await  using var Scope = app.Services.CreateAsyncScope();
            var DbcontextService = Scope.ServiceProvider.GetRequiredService<StoreDbcontext>();
         var pendingmaigrations =  await DbcontextService.Database.GetAppliedMigrationsAsync(); 
            if (pendingmaigrations.Any())
            {
               await  DbcontextService.Database.MigrateAsync();
            }
            return app; 
        }


        public static async Task<WebApplication> DatabaseIdentityMigrateAsync(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var DbcontextService = Scope.ServiceProvider.GetRequiredService<StoreIdentityDbcontext>();
            var pendingmaigrations = await DbcontextService.Database.GetAppliedMigrationsAsync();
            if (pendingmaigrations.Any())
            {
                await DbcontextService.Database.MigrateAsync();
            }
            return app;
        }



        public static async Task<WebApplication> SeedDataAsync (this WebApplication app)
        {
           await using var Scope = app.Services.CreateAsyncScope();
            var DataInitializerService = Scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");
           await DataInitializerService.IntializeAsync(); 
            return app; 

        }


        public static async Task<WebApplication> SeedIdentityDataAsync(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var DataInitializerService = Scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");
            await DataInitializerService.IntializeAsync();
            return app;

        }


    }
}
