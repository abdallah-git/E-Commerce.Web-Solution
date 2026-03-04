using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IDatabase = StackExchange.Redis.IDatabase;

namespace E_Commerce.Persistence.Repositiories
{
    public class CasheRepository : ICasheRepository
    {
        private readonly IDatabase _database; 
        public CasheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase(); 

        } 
        public async Task<string?> GetAsync(string CasheKey)
        {
            var CasheValue = await _database.StringGetAsync(CasheKey);

            return CasheValue.IsNullOrEmpty ? null : CasheValue.ToString(); 
        }

        public async Task SetAsync(string CashKey, string CasheValue, TimeSpan TimeToLive)
        {

            await _database.StringSetAsync(CashKey, CasheValue, TimeToLive); 



        }
    }
}
