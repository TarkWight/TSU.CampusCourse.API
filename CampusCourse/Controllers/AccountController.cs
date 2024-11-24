using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ApplicationDbContext _db;

        public AccountController(IAccountService accountService, ApplicationDbContext db)
        {
            _accountService = accountService;
            _db = db;
        }

        public class Response
        {
            public object? Data { get; set; }
        }






        [HttpGet("test")]
        [AllowAnonymous]
        public async Task<IActionResult> Test()
        {
            var temp = _db.CampusCourses.Include(x => x.CampusCourseStudents).Select(x => new { 
                Name = x.Name,
                User = x.CampusCourseStudents.First(),
                Year = x.StartYear
            });
            
            //await _accountService.RegisterAsync(dto);
            return Ok(new Response { Data = temp});
        }

        // POST: api/account/registration
        [HttpPost("registration")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRegisterDTO dto)
        { 
            var token = await _accountService.RegisterAsync(dto);
            return Ok(token);
        }

        // POST: api/account/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO dto)
        {
            var token = await _accountService.LoginAsync(dto);
            return Ok(token);
        }

        // POST: api/account/logout
        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            _accountService.LogoutAsync();
            return Ok(new { Message = "UserModel logged out successfully" });
        }

        // GET: api/account/profile
        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _accountService.GetProfileAsync();
            return Ok(profile);
        }

        // PUT: api/account/profile
        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] EditUserProfileDTO dto)
        {
            await _accountService.UpdateProfileAsync(dto);
            return Ok(new { Message = "Profile updated successfully" });
        }
    }
}