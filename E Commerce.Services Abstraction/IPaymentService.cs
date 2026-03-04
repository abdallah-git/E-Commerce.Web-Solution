using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOS.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction
{
    public interface IPaymentService
    {

        
        Task<Result<BasketDTO>> CreateOrUpdatePaymentIntentAsync(string basketId);
        Task UpdateOrderPaymentStatus(string request, string stripeSignature);

    }
}
