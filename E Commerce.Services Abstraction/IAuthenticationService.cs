using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOS.IdentityDTOs;
using E_Commerce.Shared.DTOS.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction
{
    public interface IAuthenticationService
    {

        Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO);

        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO);


        Task<bool> CheckEmailAsync(string Email);


        Task<Result<UserDTO>> GetUserByEmailAsync(string Email);


        Task<Result<AddressDTO>> GetAddressAsync(string email);


        Task<Result<AddressDTO>> UpdateUserAddressAsync(string email, AddressDTO addressDTO);

    }
}
