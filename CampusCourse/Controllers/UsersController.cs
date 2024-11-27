using Microsoft.AspNetCore.Mvc;
using CampusCourse.Domain.Services.Interfaces;

namespace CampusCourse.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET /users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // GET /roles
        [HttpGet("roles")]
        public async Task<IActionResult> GetCurrentUserRoles()
        {
            var roles = await _userService.GetUserRolesAsync();
            return Ok(roles);
        }
    }
}
