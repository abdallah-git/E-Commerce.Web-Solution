using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOS.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction
{
    public interface IOrderService
    {

        // Create Order
        Task<Result<OrderToReturnDTO> > CreateOrderAsync(OrderDTO orderDTO , string Email);



        Task<Result<IEnumerable<DeliveryMethodDTO>>> GetAllDeliveryMethodsAsync();


        Task<Result<IEnumerable<OrderToReturnDTO>>> GetAllOrdersAsync(string email );



        Task<Result<OrderToReturnDTO>> GetOrderByIdAsync(int Id, string email); 





    }
}
