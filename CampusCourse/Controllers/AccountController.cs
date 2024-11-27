using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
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


        // POST: account/registration
        [HttpPost("registration")]
        [SwaggerOperation(Summary = "Register new user",
                          Description = "Register a new user in the system and return an authentication token.")]
        [ProducesResponseType(typeof(TokenDTO), 200)]  
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> Register([FromBody] UserRegisterDTO dto)
        { 
            var token = await _accountService.RegisterAsync(dto);
            return Ok(token);
        }

        // POST: account/login
        [HttpPost("login")]
        [SwaggerOperation(Summary = "User login",
                          Description = "Authenticate a user and return a JWT token.")]
        [ProducesResponseType(typeof(TokenDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO dto)
        {
            var token = await _accountService.LoginAsync(dto);
            return Ok(token);
        }

        // POST: account/logout
        [HttpPost("logout")]
        [SwaggerOperation(Summary = "Logout the current user",
                          Description = "Logout the current user and invalidate their session.")]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 500)]
        public IActionResult Logout()
        {
            _accountService.LogoutAsync();
            return Ok(new { Message = "User logged out successfully" });
        }

        // GET: account/profile
        [HttpGet("profile")]
        [SwaggerOperation(Summary = "Get user profile",
                          Description = "Retrieve the current user's profile information.")]
        [ProducesResponseType(typeof(UserProfileDTO), 200)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _accountService.GetProfileAsync();
            return Ok(profile);
        }

        // PUT: account/profile
        [HttpPut("profile")]
        [SwaggerOperation(Summary = "Update user profile",
                          Description = "Update the current user's profile information.")]
        [ProducesResponseType(typeof(UserProfileDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> UpdateProfile([FromBody] EditUserProfileDTO dto)
        {
            await _accountService.UpdateProfileAsync(dto);
            return Ok(new { Message = "Profile updated successfully" });
        }
    }
}
