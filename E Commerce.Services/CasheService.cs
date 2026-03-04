using E_Commerce.Domain.Contracts;
using E_Commerce.Services_Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class CasheService : ICasheService
    {
        private readonly ICasheRepository _casheRepository; 
        public CasheService(ICasheRepository casheRepository )
        {
            _casheRepository = casheRepository; 
        }
        public async Task<string?> GetAsync(string CasheKey)
        {
            return await _casheRepository.GetAsync(CasheKey); 
        }

        public async Task SetAsync(string CasheKey, object CashValue, TimeSpan TimeToLive)
        {
            var Value = JsonSerializer.Serialize(CashValue);
             await _casheRepository.SetAsync(CasheKey, Value, TimeToLive); 
        }
    }
}
