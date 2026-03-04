using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.BascketModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOS.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class BasketService : IBasketService
    {

        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper; 
        public BasketService(IBasketRepository basketRepository , IMapper mapper)
        {
           _basketRepository = basketRepository;
            _mapper = mapper; 
        }





        public async Task<BasketDTO> CreateOrUbdateBasketAsync(BasketDTO basket)
        {
            var Custmorbasket = _mapper.Map<CustmomerBascket>(basket);
            var CreatedOrUpdatedBasket = await _basketRepository.CreateorUpdateBasketAsync(Custmorbasket);

            return _mapper.Map<BasketDTO>(CreatedOrUpdatedBasket); 




        }

        public Task<bool> DeleteBasketAsync(string basketid)
        {
            return _basketRepository.DeleteBasketAsync(basketid); 
        }

        public async Task<BasketDTO> GetBasketAsync(string basketid)
        {


            var Basket = await _basketRepository.GetBasketAsync(basketid);

            if (Basket == null)
            {
                throw new BasketNotFoundException(basketid); 

            }

            
            return _mapper.Map<BasketDTO>(Basket); 


        }
    }
}
