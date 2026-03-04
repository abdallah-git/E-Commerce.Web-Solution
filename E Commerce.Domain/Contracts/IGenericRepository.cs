using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    
     public interface IGenericRepository<Tentity ,Tkey> where Tentity : BaseEntity<Tkey>
    {
        Task<IEnumerable<Tentity>> GetAllAsync();

        Task<IEnumerable<Tentity>> GetAllAsync(ISpecifications<Tentity, Tkey> specifications);


        Task<Tentity?> GetByIdAsync(Tkey id);

        Task<Tentity?> GetByIdAsync(ISpecifications<Tentity,Tkey> specifications);


        Task AddAsync(Tentity entity);

        void Remove(Tentity entity);

        void Update(Tentity entity);



        Task<int> CountAsync(ISpecifications<Tentity, Tkey> specifications); 

    }
}
