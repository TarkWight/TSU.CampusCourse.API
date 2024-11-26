using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Models.JoinTables;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CampusCourse.Domain.Services
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserContextHelper _userContextHelper;
        public CourseService(ApplicationDbContext dbContext, UserContextHelper userContextHelper)
        {
            _dbContext = dbContext;
            _userContextHelper = userContextHelper;
        }

        public async Task<CourseFullDetailDTO> AddTeacherToCourseAsync(Guid courseId, AddTeacherToCourseDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers) 
                    .ThenInclude(ct => ct.Teacher)  
                .Include(c => c.StudentCourseMarks)  
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new NotFoundException($"Course not found.");

            var teacher = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == dto.TeacherId);

            if (teacher == null)
                throw new NotFoundException($"Teacher not found.");

            if (course.CampusCourseTeachers.Any(t => t.TeacherId == dto.TeacherId))
            {
                throw new ConflictException($"Teacher is already assigned to the course.");
            }

            var campusCourseTeacher = new CampusCourseTeachers
            {
                CampusCourseId = courseId,
                TeacherId = dto.TeacherId
            };

            course.CampusCourseTeachers.Add(campusCourseTeacher);

            await _dbContext.SaveChangesAsync();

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


        public async Task<CourseFullDetailDTO> GetCourseDetailsAsync(Guid courseId)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers)
                    .ThenInclude(t => t.Teacher)
                .Include(c => c.StudentCourseMarks)
                    .ThenInclude(sc => sc.Student)
                .Include(c => c.CampusCourseNotifications)
                    .ThenInclude(ccn => ccn.Notification)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new NotFoundException($"Course not found.");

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
                }).ToList(),
                Notifications = course.CampusCourseNotifications.Select(ccn => new NotificationDTO
                {
                    Text = ccn.Notification.Text,
                    IsImportant = ccn.Notification.IsImportant
                }).ToList()
            };
        }


        Task<GroupCoursesDTO> ICourseService.CreateCourseForGroupAsync(Guid groupId, CreateCampusCourseDTO dto)
        {
            throw new NotImplementedException();
        }

        public async Task<CourseFullDetailDTO> CreateNotificationAsync(Guid courseId, NotificationDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers)
                    .ThenInclude(ct => ct.Teacher)
                .Include(c => c.StudentCourseMarks)
                    .ThenInclude(sc => sc.Student)
                .Include(c => c.CampusCourseNotifications) 
                    .ThenInclude(ccn => ccn.Notification) 
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new NotFoundException("Course not found.");

            var notification = new Notifications
            {
                Id = Guid.NewGuid(),
                Text = dto.Text,
                IsImportant = dto.IsImportant,
            };
            _dbContext.Notifications.Add(notification);

            var courseNotification = new CampusCourseNotifications
            {
                Id = Guid.NewGuid(),
                CampusCourseId = course.Id,
                NotificationId = notification.Id
            };
            _dbContext.CampusCourseNotifications.Add(courseNotification);

            await _dbContext.SaveChangesAsync();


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
                }).ToList(),
                Notifications = course.CampusCourseNotifications.Select(ccn => new NotificationDTO
                {
                    Text = ccn.Notification.Text,
                    IsImportant = ccn.Notification.IsImportant
                }).ToList()
            };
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
