using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Domain.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserContextHelper _userContextHelper;

        public UserService(ApplicationDbContext dbContext, UserContextHelper userContextHelper)
        {
            _dbContext = dbContext;
            _userContextHelper = userContextHelper;
        }


        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            return await _dbContext.Users
                .Select(user => new UserDTO
                {
                    Id = user.Id,
                    FullName = user.FullName
                })
                .ToListAsync();
        }

        public async Task<UserRolesDTO> GetUserRolesAsync()
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
            if (user == null)
                throw new NotFoundException("User not found.");

            var isTeacher = await _dbContext.CampusCourseTeachers.AnyAsync(t => t.TeacherId == currentUserId);
            var isStudent = await _dbContext.CampusCourseStudents.AnyAsync(s => s.StudentId == currentUserId);

            return new UserRolesDTO
            {
                IsAdmin = user.Role == UserRole.Admin,
                IsTeacher = isTeacher,
                IsStudent = isStudent
            };

        }
    }
}
