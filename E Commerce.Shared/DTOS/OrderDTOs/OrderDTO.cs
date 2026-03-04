using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DTOS.OrderDTOs
{
    
    public class OrderDTO
    {
        public string BasketID { get; set; } 

        public int DeliveryMethodId { get; set; }


        public AddressDTO ShipToAddress { get; set; }



    }



    
}
