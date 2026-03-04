using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.BascketModule;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Repositiories
{
    public class BasketRepository : IBasketRepository
    {

        private readonly IDatabase _database; 
        public BasketRepository(IConnectionMultiplexer connection)
        {

            _database = connection.GetDatabase(); 
            
        }
        public async Task<CustmomerBascket?> CreateorUpdateBasketAsync(CustmomerBascket basket, TimeSpan timetolive = default)
        {
            var JsonBasket = JsonSerializer.Serialize(basket);
            var IsCreatedOrUpdated = await _database.StringSetAsync(basket.Id, JsonBasket,
                (timetolive == default ? TimeSpan.FromDays(7) : timetolive)); 
            if (IsCreatedOrUpdated)
            {
                return await GetBasketAsync(basket.Id); 
            }

            else
            {
                return null; 
            }


        }

        public async Task<bool> DeleteBasketAsync(string basketId)
        {

            return  await _database.KeyDeleteAsync(basketId); 



        }

        public async Task<CustmomerBascket?> GetBasketAsync(string basketId)
        {
            var Basket = await _database.StringGetAsync(basketId);

            if (Basket.IsNullOrEmpty)
            {
                return null;
            }

            return JsonSerializer.Deserialize<CustmomerBascket>(Basket!);
        }





    }
}

