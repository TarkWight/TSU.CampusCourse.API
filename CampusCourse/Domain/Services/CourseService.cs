using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Models.JoinTables;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Linq;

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

            return CreateCourseFullDetailDTO(course);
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

            return CreateCourseFullDetailDTO(course);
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


            return CreateCourseFullDetailDTO(course);
        }

        public async Task<CourseFullDetailDTO> EditCourseStatusAsync(Guid courseId, EditCourseStatusDTO dto)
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

            course.Status = dto.Status;

            _dbContext.CampusCourses.Update(course);
            await _dbContext.SaveChangesAsync();

            return CreateCourseFullDetailDTO(course);
        }

        public async Task<CourseFullDetailDTO> EditRequirementsAndAnnotationsAsync(Guid courseId, EditCampusCourseRequirementsAndAnnotationsDTO dto)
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

            course.Requirements = dto.Requirements;
            course.Annotations = dto.Annotations;

            _dbContext.CampusCourses.Update(course);
            await _dbContext.SaveChangesAsync();

            return CreateCourseFullDetailDTO(course);

        }

        public async Task<CourseFullDetailDTO> EditCampusCourseAsync(Guid courseId, EditCampusCourseDTO dto)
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

            course.Name = dto.Name;
            course.StartYear = dto.StartYear;
            course.MaximumStudentsCount = dto.MaximumStudentsCount;
            course.Semester = dto.Semester;
            course.Requirements = dto.Requirements;
            course.Annotations = dto.Annotations;

            if (course.MainTeacherId != dto.MainTeacherId)
            {
                course.MainTeacherId = dto.MainTeacherId;
            }

            _dbContext.CampusCourses.Update(course);
            await _dbContext.SaveChangesAsync();

            return CreateCourseFullDetailDTO(course);
        }

        public async Task SignUpForCourseAsync(Guid courseId)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers)
                .Include(c => c.CampusCourseStudents)
                .Include(c => c.StudentCourseMarks)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new NotFoundException("Course not found.");

            if (course.Status != CourseStatuses.OpenForAssigning)
                throw new BadRequestException("The course is closed for new applications.");

            if (course.CampusCourseTeachers.Any(ct => ct.TeacherId == currentUserId))
                throw new BadRequestException("You cannot sign up for a course you are teaching.");

            if (course.CampusCourseStudents.Any(cs => cs.StudentId == currentUserId))
                throw new BadRequestException("You are already signed up for this course.");

            if (course.StudentsInQueueCount >= course.MaximumStudentsCount)
                throw new BadRequestException("The queue is full.");

            if (course.StudentsEnrolledCount >= course.MaximumStudentsCount)
            {
                throw new BadRequestException("The course is full.");
            }
            else
            {
                // Добавляем запись об оценках студента
                var studentMarks = new StudentCourseMarks
                {
                    Id = Guid.NewGuid(),
                    CampusCourseId = courseId,
                    StudentId = currentUserId, // Прямая связь с User
                    Status = StudentStatuses.InQueue,
                    MidtermResult = StudentMarks.NotDefined,
                    FinalResult = StudentMarks.NotDefined
                };

                _dbContext.StudentCourseMarks.Add(studentMarks);

                // Добавляем запись о студенте в курс
                var studentInCourse = new CampusCourseStudents
                {
                    Id = Guid.NewGuid(),
                    CampusCourseId = courseId,
                    StudentId = currentUserId
                };

                _dbContext.CampusCourseStudents.Add(studentInCourse);

                // Увеличиваем счётчик студентов в очереди
                course.StudentsInQueueCount++;

                await _dbContext.SaveChangesAsync();
            }
        }



        public async Task<CourseFullDetailDTO> EditStudentStatusAsync(Guid courseId, Guid studentId, EditCourseStudentStatusDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseStudents)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new NotFoundException("Course not found.");

            return CreateCourseFullDetailDTO(course);
        }






        //# In progress


        Task<CourseDetailDTO> ICourseService.EditStudentMarkAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto)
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

        Task<GroupCoursesDTO> ICourseService.CreateCourseForGroupAsync(Guid groupId, CreateCampusCourseDTO dto)
        {
            throw new NotImplementedException();
        }

        Task ICourseService.DeleteCampusCourseAsync(Guid courseId)
        {
            throw new NotImplementedException();
        }

        //## HELPFULL
        private CourseFullDetailDTO CreateCourseFullDetailDTO(CampusCourses course)
        {
            var allStudents = course.StudentCourseMarks
                .Select(sc => new StudentInfoDTO
                {
                    Id = sc.StudentId,
                    Name = sc.Student.FullName,
                    Email = sc.Student.Email,
                    Status = sc.MidtermResult != StudentMarks.NotDefined || sc.FinalResult != StudentMarks.NotDefined
                        ? StudentStatuses.Accepted
                        : StudentStatuses.InQueue,
                    MidtermResult = sc.MidtermResult != StudentMarks.NotDefined ? sc.MidtermResult : StudentMarks.NotDefined,
                    FinalResult = sc.FinalResult != StudentMarks.NotDefined ? sc.FinalResult : StudentMarks.NotDefined
                })
                .ToList();

            return new CourseFullDetailDTO
            {
                Id = course.Id,
                Name = course.Name,
                StartYear = course.StartYear,
                Semester = course.Semester,
                MaximumStudentsCount = course.MaximumStudentsCount,
                StudentsEnrolledCount = course.StudentsEnrolledCount,
                StudentsInQueueCount = course.StudentsInQueueCount,
                Status = course.Status,
                Annotations = course.Annotations,
                Requirements = course.Requirements,
                Teachers = course.CampusCourseTeachers.Select(t => new TeacherInfoDTO
                {
                    Id = t.Teacher.Id,
                    Name = t.Teacher.FullName,
                    Email = t.Teacher.Email,
                    IsMain = t.TeacherId == course.MainTeacherId
                }).ToList(),
                Students = allStudents, 
                Notifications = course.CampusCourseNotifications.Select(ccn => new NotificationDTO
                {
                    Text = ccn.Notification.Text,
                    IsImportant = ccn.Notification.IsImportant
                }).ToList()
            };
        }




    }
}
