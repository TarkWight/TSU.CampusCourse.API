using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace CampusCourse.Controllers
{
    [Route("user")]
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
        [SwaggerOperation(Summary = "Get all users",
                          Description = "Retrieve a list of all users in the system.")]
        [ProducesResponseType(typeof(List<UserDTO>), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(await _userService.GetAllUsersAsync());
        }

        // GET /users/roles
        [HttpGet("roles")]
        [SwaggerOperation(Summary = "Get current user roles",
                          Description = "Retrieve roles and permissions of the currently authenticated user.")]
        [ProducesResponseType(typeof(UserRolesDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> GetCurrentUserRoles()
        {
           
            return Ok(await _userService.GetUserRolesAsync());
        }
    }
}
