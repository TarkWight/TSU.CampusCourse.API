using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("account")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }


        [HttpPost("registration")]
        [SwaggerOperation(Summary = "Register new user",
                          Description = "Register a new user in the system and return an authentication token.")]
        [ProducesResponseType(typeof(TokenDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> Register([FromBody] UserRegisterDTO dto)
        {
            return Ok(await _accountService.RegisterAsync(dto));
        }

        [HttpPost("login")]
        [SwaggerOperation(Summary = "User login",
                          Description = "Authenticate a user and return a JWT token.")]
        [ProducesResponseType(typeof(TokenDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO dto)
        {
            return Ok(await _accountService.LoginAsync(dto));
        }

        [HttpPost("logout")]
        [SwaggerOperation(Summary = "AddTokenToBlackList the current user",
                  Description = "AddTokenToBlackList the current user and invalidate their session.")]
        [Authorize]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();
            return Ok(); //TODO: Решить, отправлять ли true\false
        }


        [HttpGet("profile")]
        [SwaggerOperation(Summary = "Get user profile",
                          Description = "Retrieve the current user's profile information.")]
        [Authorize]
        [ProducesResponseType(typeof(UserProfileDTO), 200)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> GetProfile()
        {
            return Ok(await _accountService.GetProfileAsync());
        }

        [HttpPut("profile")]
        [SwaggerOperation(Summary = "Update user profile",
                          Description = "Update the current user's profile information.")]
        [Authorize]
        [ProducesResponseType(typeof(UserProfileDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> UpdateProfile([FromBody] EditUserProfileDTO dto)
        {


            return Ok(await _accountService.UpdateProfileAsync(dto));
        }
    }
}
