using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models;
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
        private readonly ApplicationDbContext _dbContext;
        private readonly UserContextHelper _userContextHelper;

        public UsersController(ApplicationDbContext dbContext, UserContextHelper userContextHelper)
        {
            _dbContext = dbContext;
            _userContextHelper = userContextHelper;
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
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var users = await _dbContext.Users
                .Select(user => new UserDTO
                {
                    Id = user.Id,
                    FullName = user.FullName
                })
                .ToListAsync();

            return Ok(users);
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
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
            if (user == null)
                throw new NotFoundException("User not found.");

            var isTeacher = await _dbContext.CampusCourseTeachers.AnyAsync(t => t.TeacherId == currentUserId);
            var isStudent = await _dbContext.CampusCourseStudents.AnyAsync(s => s.StudentId == currentUserId);

            var roles = new UserRolesDTO
            {
                IsAdmin = user.Role == UserRole.Admin,
                IsTeacher = isTeacher,
                IsStudent = isStudent
            };

            return Ok(roles);
        }
    }
}
