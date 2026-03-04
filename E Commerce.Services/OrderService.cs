using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Services.Specifications.OrderSpecefications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOS.OrderDTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class OrderService : IOrderService
    {

        private readonly   IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IBasketRepository basketRepository; 

        public OrderService( IUnitOfWork unitOfWork , IMapper mapper , IBasketRepository basketRepository   )
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.basketRepository = basketRepository; 
        }

        public async Task<Result<OrderToReturnDTO>> CreateOrderAsync(OrderDTO orderDTO, string Email)
        {

            var OrderAddress = mapper.Map< OrderAddress>(orderDTO.ShipToAddress); 

            var Basket =  await basketRepository.GetBasketAsync(orderDTO.BasketID);


            if (Basket == null) return Error.NotFound("Basket.NotFound" ,$" Basket With Id {orderDTO.BasketID} is not found ");


            if (Basket.PaymentIntentID is null)
                return Error.Validation("Paymentintent was not found"); 


            List<OrderItem> OrderItems = new List<OrderItem>();
            foreach (var item in Basket.Items)
            {
                var Product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
                if (Product == null) return Error.NotFound("Product.NotFound", $" Product With Id {item.Id} is not found ");
                OrderItems.Add(CreateOrderItem(item, Product)); 
            }

            var DeliveryMethod = await unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(orderDTO.DeliveryMethodId);
            if (DeliveryMethod == null) return Error.NotFound("DeliveryMethod.NotFound", $" DeliveryMethod With Id {orderDTO.DeliveryMethodId} is not found ");

            var SubTotal = OrderItems.Sum(i => i.Price * i.Quantity);

            var Orderspec = new Orderwithpaymentintentspecefication(Basket.PaymentIntentID);
            var OrderExistWithPaymentIntent = await unitOfWork.GetRepository<Order, int>().GetByIdAsync(Orderspec);
            if(OrderExistWithPaymentIntent is not null)
            {
                unitOfWork.GetRepository<Order, int>()
                    .Remove(OrderExistWithPaymentIntent);
            }


            var Order = new Order()
            {
                Address = OrderAddress,
                DeliveryMethod = DeliveryMethod,
                PaymentIntentId=Basket.PaymentIntentID,
                SubTotal = SubTotal,
                Items = OrderItems,
                UserEmail = Email
            };

            await unitOfWork.GetRepository<Order, int>().AddAsync(Order);

            var Result = await unitOfWork.SaveChangesAsync() > 0;

            if (!Result) return Error.Failure("Order.Failure", "Order can not be Created ");


            return mapper.Map<OrderToReturnDTO>(Order); 




        }



        public async Task<Result<IEnumerable<DeliveryMethodDTO>>> GetAllDeliveryMethodsAsync()
        {

            var deliverymethod = await unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();

            if (!deliverymethod.Any())
                return Error.NotFound("DeliveryMethod.NotFound", "No Delivey Method found ");


            var Data = mapper.Map<IEnumerable<DeliveryMethod>, IEnumerable<DeliveryMethodDTO>>(deliverymethod);

            if (Data is null)
                return Error.NotFound("DeliveryMethod.NotFound", "No Delivey Method found ");
          
                return Result<IEnumerable<DeliveryMethodDTO>>.Ok(Data);

            




           

        }



        public async Task<Result<IEnumerable<OrderToReturnDTO>>> GetAllOrdersAsync(string email)
        { 

            var Orderspec = new OrderSpecefication(email);
            var Orders = await unitOfWork.GetRepository<Order, int>().GetAllAsync(Orderspec);
            if (!Orders.Any())
                return Error.NotFound("Orders.NotFound",
                    $"No Orders found for the user with email : {email}");


            var Data = mapper.Map<IEnumerable<Order>, IEnumerable<OrderToReturnDTO>>(Orders);

            return Result<IEnumerable<OrderToReturnDTO>>.Ok(Data); 




        }





        public async Task<Result<OrderToReturnDTO>> GetOrderByIdAsync(int Id, string email)
        {


            var Orderspec = new OrderSpecefication(Id, email);
            var Order = await unitOfWork.GetRepository<Order, int>().GetByIdAsync(Orderspec);

            if (Order is null)
                return Error.NotFound("Order.NotFound", "Order with this id is not found ");

            var data = mapper.Map<Order, OrderToReturnDTO>(Order);

            return Result<OrderToReturnDTO>.Ok(data);


        }





        private static OrderItem CreateOrderItem (Domain.Entities.BascketModule.BasketItem item , Product product)
        {
            return new OrderItem()
            {
                Product = new ProductItemOrderd() { ProductId = product.Id, ProductName = product.Name, PictureUrl = product.PictureUrl },
                Price = product.Price,
                Quantity = item.Quantity,

            }; 
        }

       
    }
}
