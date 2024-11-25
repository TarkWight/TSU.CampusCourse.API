using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CampusCourse.Domain.Services
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CourseService(ApplicationDbContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public Task<CourseFullDetailDTO> AddTeacherToCourseAsync(Guid courseId, AddTeacherToCourseDTO dto)
        {
            throw new NotImplementedException();
        }

        public async Task<CourseFullDetailDTO> GetCourseDetailsAsync(Guid courseId)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("user_id");
            if (userIdClaim == null)
                throw new UnauthorizedException("User ID not found in token.");
         
            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers) 
                    .ThenInclude(t => t.Teacher)      
                .Include(c => c.StudentCourseMarks)   
                    .ThenInclude(sc => sc.Student)    
                .FirstOrDefaultAsync(c => c.Id == courseId); 

            if (course == null)
                throw new NotFoundException($"Course with ID {courseId} not found.");

            return new CourseFullDetailDTO
            {
                Id = course.Id,
                Name = course.Name,
                StartYear = course.StartYear,
                Semester = course.Semester,
                MaximumStudentsCount = course.MaximumStudentsCount,
                Annotations = course.Annotations,
                Requirements = course.Requirements,
                Teachers = course.CampusCourseTeachers.Select(t => new TeacherInfoDTO
                {
                    Id = t.Teacher.Id,
                    Name = t.Teacher.FullName,
                    Email = t.Teacher.Email
                }).ToList(),
                Students = course.StudentCourseMarks.Select(sc => new StudentInfoDTO
                {
                    Id = sc.Student.Student.Id,
                    Name = sc.Student.Student.FullName,
                    Email = sc.Student.Student.Email,
                    Status = sc.Status,
                    MidtermResult = sc.MidtermResult, 
                    FinalResult = sc.FinalResult 
                }).ToList()
            };
        }


        Task<GroupCoursesDTO> ICourseService.CreateCourseForGroupAsync(Guid groupId, CreateCampusCourseDTO dto)
        {
            throw new NotImplementedException();
        }

        Task ICourseService.CreateNotificationAsync(Guid courseId, NotificationDTO dto)
        {
            throw new NotImplementedException();
        }

        Task ICourseService.DeleteCampusCourseAsync(Guid courseId)
        {
            throw new NotImplementedException();
        }

        Task<CourseFullDetailDTO> ICourseService.EditCampusCourseAsync(Guid courseId, EditCampusCourseDTO dto)
        {
            throw new NotImplementedException();
        }

        Task ICourseService.EditCourseStatusAsync(Guid courseId, EditCourseStatusDTO dto)
        {
            throw new NotImplementedException();
        }

        Task<CourseFullDetailDTO> ICourseService.EditRequirementsAndAnnotationsAsync(Guid courseId, EditCampusCourseRequirementsAndAnnotationsDTO dto)
        {
            throw new NotImplementedException();
        }

        Task<CourseDetailDTO> ICourseService.EditStudentMarkAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto)
        {
            throw new NotImplementedException();
        }

        Task ICourseService.EditStudentStatusAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto)
        {
            throw new NotImplementedException();
        }


        Task<GroupCoursesDTO> ICourseService.GetTeachingCoursesAsync()
        {
            throw new NotImplementedException();
        }

        Task<GroupCoursesDTO> ICourseService.GetUserCoursesAsync()
        {
            throw new NotImplementedException();
        }

        Task ICourseService.SignUpForCourseAsync(Guid courseId)
        {
            throw new NotImplementedException();
        }
    }
}
