using E_Commerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications.OrderSpecefications
{
    public class Orderwithpaymentintentspecefication : BaseSpecifications<Order , int> 

    {
        public Orderwithpaymentintentspecefication(string PaymentIntentId) : base (x=>x.PaymentIntentId==PaymentIntentId)
        {
            
        }

    }
}
