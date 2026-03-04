using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction
{
    public interface ICasheService
    {

        Task<string?> GetAsync(string CasheKey);


        Task SetAsync(string CasheKey, object CashValue, TimeSpan TimeToLive); 





    }
}
