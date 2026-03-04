using E_Commerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications.OrderSpecefications
{
    public class OrderSpecefication:BaseSpecifications<Order,int>

    {

        public OrderSpecefication(string email) :base(x=>x.UserEmail == email)
        {
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x => x.Items);
            AddOrderByDescending(x => x.OrderDate);


        }



        public OrderSpecefication(int Id , string email ) :base(o=>o.UserEmail==email && o.Id == Id)
        {

            AddInclude(o => o.DeliveryMethod);
            AddInclude(x => x.Items);


        }




    }
}
