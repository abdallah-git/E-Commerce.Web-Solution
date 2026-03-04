using E_Commerce.Shared.DTOS.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction
{
    public interface IBasketService
    {


        Task<BasketDTO> GetBasketAsync(string id);

        Task<BasketDTO> CreateOrUbdateBasketAsync(BasketDTO basket);


        Task<bool> DeleteBasketAsync(string id); 




    }
}
