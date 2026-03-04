using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOS.OrderDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{


    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService orderService1;
        public OrdersController(IOrderService orderService)
        {
            orderService1 = orderService;
        }

        [Authorize]
        [HttpPost]

        public async Task<ActionResult<OrderToReturnDTO>> CreateOrder(OrderDTO order)
        {

            var result = await orderService1.CreateOrderAsync(order, GetEmailFromToken());
            return HandleResult(result);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDTO>>> GetOrders()
        {

            var email = User.FindFirstValue(ClaimTypes.Email!);
            var result = await orderService1.GetAllOrdersAsync(GetEmailFromToken());
            return HandleResult(result);
        }


        [Authorize]
        [HttpGet("{id:int}")]
             public async  Task<ActionResult<OrderToReturnDTO>> GetOrder (int id )
        {


            var result = await orderService1.GetOrderByIdAsync(id, GetEmailFromToken());
            return HandleResult(result); 


        }



        [AllowAnonymous]
        [HttpGet("deliveryMethods")]

        public async Task<ActionResult<IEnumerable<DeliveryMethodDTO>>> GetDeliveryMethods()
        {


            var result = await orderService1.GetAllDeliveryMethodsAsync();

            return HandleResult(result); 
        }









    }
}




    








    


