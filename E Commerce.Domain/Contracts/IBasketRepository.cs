using E_Commerce.Domain.Entities.BascketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IBasketRepository
    {



        Task<CustmomerBascket?> GetBasketAsync(string basketId);


        Task<CustmomerBascket?> CreateorUpdateBasketAsync(CustmomerBascket bascket, TimeSpan timetolive = default);


        Task<bool> DeleteBasketAsync(string basketId); 


    }
}

