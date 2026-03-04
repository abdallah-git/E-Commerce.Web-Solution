using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOS.IdentityDTOs;
using E_Commerce.Shared.DTOS.OrderDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService authenticationService; 
        public AuthenticationController(IAuthenticationService authenticationService )
        {
            this.authenticationService = authenticationService; 
        }

        [HttpPost("Login")]

        public async Task< ActionResult<UserDTO>> Login (LoginDTO loginDTO)
        {
            var Result = await authenticationService.LoginAsync(loginDTO);
            return HandleResult(Result); 
        }

        [HttpPost("Register")]

        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO )
        {
            var Result = await authenticationService.RegisterAsync(registerDTO);
            return HandleResult(Result);
        }


        [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmail(string Email)
        {
            var Result = await authenticationService.CheckEmailAsync(Email);
            return Ok(Result);
        }


        [Authorize]
        [HttpGet("CurrentUser")]


        public async Task<ActionResult<UserDTO>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var Result = await authenticationService.GetUserByEmailAsync(Email!);

            return HandleResult(Result);
        }




        [ProducesResponseType<AddressDTO>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDTO>> GetAddress()
        {
            var email = GetEmailFromToken();
            var result = await authenticationService.GetAddressAsync(email);
            return HandleResult(result);
        }

        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDTO>> UpdateAddress(AddressDTO addressDTO)
        {
            var email = GetEmailFromToken();
            var result = await authenticationService.UpdateUserAddressAsync(email, addressDTO);
            return HandleResult(result);
        }


    }
}
