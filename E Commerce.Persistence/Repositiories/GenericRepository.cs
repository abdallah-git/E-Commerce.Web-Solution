using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Persistence.Data.Dbcontexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Repositiories
{
    public class GenericRepository<Tentity, Tkey> : IGenericRepository<Tentity, Tkey> where Tentity : BaseEntity<Tkey>
    {

        private readonly StoreDbcontext dbcontext1; 
        public GenericRepository(StoreDbcontext dbcontext)
        {
            dbcontext1 = dbcontext; 
        }
        public async Task AddAsync(Tentity entity)
        {
            await dbcontext1.Set<Tentity>().AddAsync(entity); 
        }

       

        public async Task<IEnumerable<Tentity>> GetAllAsync() => await dbcontext1.Set<Tentity>().ToListAsync();

        public async Task<IEnumerable<Tentity>> GetAllAsync(ISpecifications<Tentity, Tkey> specifications)
        {


            return await SpecificationEvaluater.CreateQuery(dbcontext1.Set<Tentity>(), specifications).ToListAsync(); 
        }

        public async Task<Tentity?> GetByIdAsync(Tkey id)
        {
             return  await  dbcontext1.Set<Tentity>().FindAsync(id); 
        }

        public async Task<Tentity?> GetByIdAsync(ISpecifications<Tentity, Tkey> specifications)
        {


            return await SpecificationEvaluater.CreateQuery(dbcontext1.Set<Tentity>(), specifications).FirstOrDefaultAsync(); 


        }

        public void Remove(Tentity entity)
        {
            dbcontext1.Remove(entity); 
        }

        public void Update(Tentity entity)
        {
            dbcontext1.Update(entity); 
        }



        public async Task<int> CountAsync(ISpecifications<Tentity, Tkey> specifications)
        {
            return await SpecificationEvaluater.CreateQuery(dbcontext1.Set<Tentity>(), specifications).CountAsync(); 
        }


    }
}
