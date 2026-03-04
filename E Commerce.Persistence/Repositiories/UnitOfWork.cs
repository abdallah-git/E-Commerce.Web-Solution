using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Persistence.Data.Dbcontexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Repositiories
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly StoreDbcontext dbcontext1;
        private readonly Dictionary<Type, object> _repositories = []; 
        public UnitOfWork(StoreDbcontext dbcontext)
        {
            dbcontext1 = dbcontext;
        }






        public IGenericRepository<Tentity, Tkey> GetRepository<Tentity, Tkey>() where Tentity : BaseEntity<Tkey>
        {
            var EntityType = typeof(Tentity);

            if (_repositories.TryGetValue(EntityType, out object? repository))
                return (IGenericRepository<Tentity, Tkey>)repository;


            var NewRepo = new GenericRepository<Tentity, Tkey>(dbcontext1);

            _repositories[EntityType] = NewRepo;

            return NewRepo; 

          
        }




        public async Task<int> SaveChangesAsync()
        {
           return await dbcontext1.SaveChangesAsync(); 
        }
    }
}
