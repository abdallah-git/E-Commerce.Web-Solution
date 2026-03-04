using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOS.BasketDTOs;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stripe;
using Product = E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
       
        public PaymentService(IBasketRepository basketRepository, IUnitOfWork unitOfWork,
            IConfiguration configuration,
            IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _mapper = mapper;



        }
        public async Task<Result<BasketDTO>> CreateOrUpdatePaymentIntentAsync(string basketId)
        {
            var SKey = _configuration["Stripe:SKey"];
            if (SKey == null)
                return Error.Failure("Faild to Optain Secret key value ");
            StripeConfiguration.ApiKey = SKey;




            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket is null)
                return Error.NotFound("Basket not found");
            if (basket.DeliveryMethodId is null)
                return Error.Validation("Delivery method is not selected in the basket");
            var method = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(basket.DeliveryMethodId.Value);
            if (method is null)
                return Error.NotFound("Delivery method not found");
            basket.ShippingPrice = method.Price;

            foreach (var item in basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(item.Id);

                if (product is null)
                    return Error.NotFound("ProductItem.NotFound");

                item.Price = product.Price;
                item.ProductName = product.Name;
                item.PictureUrl = product.PictureUrl;
            }

            long amount = (long)(basket.Items.Sum(I => I.Quantity * I.Price) * 100);


            var stripeService = new PaymentIntentService();
            if (basket.PaymentIntentID is null)
            {
                var options = new PaymentIntentCreateOptions
                {
                    Amount = amount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"],
                };
                var paymentIntent = await stripeService.CreateAsync(options);

                basket.PaymentIntentID = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                var options = new PaymentIntentUpdateOptions { Amount = amount };

                await stripeService.UpdateAsync(basket.PaymentIntentID, options);
            }

            await _basketRepository.CreateorUpdateBasketAsync(basket);

            return _mapper.Map<BasketDTO>(basket);
        }





    


        public Task UpdateOrderPaymentStatus(string request, string stripeSignature)
        {
            throw new NotImplementedException();
        }
    }
}
