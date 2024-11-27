using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Models.JoinTables;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.EntityFrameworkCore;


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

            return await GetCourseDetailsAsync(courseId);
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

            var allStudents = course.StudentCourseMarks
                .Select(sc => new StudentInfoDTO
                {
                    Id = sc.StudentId,
                    Name = sc.Student.FullName,
                    Email = sc.Student.Email,
                    Status = sc.Status,
                    MidtermResult = sc.MidtermResult,
                    FinalResult = sc.FinalResult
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

            return await GetCourseDetailsAsync(courseId);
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

            return await GetCourseDetailsAsync(courseId);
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

            return await GetCourseDetailsAsync(courseId);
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

            return await GetCourseDetailsAsync(courseId);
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
                var studentMarks = new StudentCourseMarks
                {
                    Id = Guid.NewGuid(),
                    CampusCourseId = courseId,
                    StudentId = currentUserId, 
                    Status = StudentStatuses.InQueue,
                    MidtermResult = StudentMarks.NotDefined,
                    FinalResult = StudentMarks.NotDefined
                };

                _dbContext.StudentCourseMarks.Add(studentMarks);

                var studentInCourse = new CampusCourseStudents
                {
                    Id = Guid.NewGuid(),
                    CampusCourseId = courseId,
                    StudentId = currentUserId
                };

                _dbContext.CampusCourseStudents.Add(studentInCourse);

                course.StudentsInQueueCount++;

                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<List<GroupCourseDetailDTO>> CreateCourseForGroupAsync(Guid groupId, CreateCampusCourseDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var group = await _dbContext.Groups
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null)
            {
                throw new NotFoundException("Group not found.");
            }

            var newCourse = new CampusCourses
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                StartYear = dto.StartYear,
                MaximumStudentsCount = dto.MaximumStudentsCount,
                StudentsEnrolledCount = 0,
                StudentsInQueueCount = 0,
                Status = CourseStatuses.Created,
                Semester = dto.Semester,
                Requirements = dto.Requirements,
                Annotations = dto.Annotations,
                MainTeacherId = dto.MainTeacherId
            };

            _dbContext.CampusCourses.Add(newCourse);
            await _dbContext.SaveChangesAsync();

            var mainTeacherCourseRelation = new CampusCourseTeachers
            {
                CampusCourseId = newCourse.Id,
                TeacherId = dto.MainTeacherId
            };

            _dbContext.CampusCourseTeachers.Add(mainTeacherCourseRelation);
            await _dbContext.SaveChangesAsync();

            var groupCourse = new GroupCourses
            {
                GroupId = groupId,
                CampusCourseId = newCourse.Id
            };

            _dbContext.GroupCourses.Add(groupCourse);
            await _dbContext.SaveChangesAsync();

            var groupCourses = await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == groupId)
                .Include(gc => gc.CampusCourse)
                .ToListAsync();

            var courseDTOs = groupCourses.Select(gc => new GroupCourseDetailDTO
            {
                Id = gc.CampusCourse.Id,
                Name = gc.CampusCourse.Name,
                StartYear = gc.CampusCourse.StartYear,
                MaximumStudentsCount = gc.CampusCourse.MaximumStudentsCount,
                RemainingSlotsCount = gc.CampusCourse.MaximumStudentsCount - gc.CampusCourse.StudentsEnrolledCount,
                CourseStatus = gc.CampusCourse.Status,
                Semester = gc.CampusCourse.Semester
            }).ToList();

            return courseDTOs;
        }

        public async Task<CourseFullDetailDTO> EditStudentStatusAsync(Guid courseId, Guid studentId, EditCourseStudentStatusDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.StudentCourseMarks)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new NotFoundException("Course not found.");

            var studentCourseMark = await _dbContext.StudentCourseMarks
                .FirstOrDefaultAsync(scm => scm.CampusCourseId == courseId && scm.StudentId == studentId);

            if (studentCourseMark == null)
                throw new NotFoundException("Student not found in this course.");

            studentCourseMark.Status = dto.Status;

            if (dto.Status == StudentStatuses.InQueue)
            {
                course.StudentsInQueueCount++;
            }
            else if (studentCourseMark.Status == StudentStatuses.InQueue)
            {
                course.StudentsInQueueCount--;
            }
            await _dbContext.SaveChangesAsync();

            return await GetCourseDetailsAsync(courseId);
        }

        public async Task<List<GroupCourseDetailDTO>> GetTeachingCoursesAsync()
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var teachingCourses = await _dbContext.CampusCourseTeachers
                .Where(cct => cct.TeacherId == currentUserId)
                .Select(cct => cct.CampusCourse)
                .ToListAsync();

            if (!teachingCourses.Any())
            {
                return new List<GroupCourseDetailDTO>();
            }

            var courseDTOs = teachingCourses.Select(course => new GroupCourseDetailDTO
            {
                Id = course.Id,
                Name = course.Name,
                StartYear = course.StartYear,
                MaximumStudentsCount = course.MaximumStudentsCount,
                RemainingSlotsCount = course.MaximumStudentsCount - course.StudentsEnrolledCount,
                CourseStatus = course.Status,
                Semester = course.Semester
            }).ToList();

            return courseDTOs;
        }


        public async Task DeleteCampusCourseAsync(Guid courseId)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseStudents) 
                .Include(c => c.CampusCourseTeachers)
                .Include(c => c.StudentCourseMarks)
                .Include(c => c.CampusCourseNotifications)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new NotFoundException("Course not found.");

            _dbContext.CampusCourseStudents.RemoveRange(course.CampusCourseStudents);
            _dbContext.CampusCourseTeachers.RemoveRange(course.CampusCourseTeachers);
            _dbContext.StudentCourseMarks.RemoveRange(course.StudentCourseMarks);
            _dbContext.CampusCourseNotifications.RemoveRange(course.CampusCourseNotifications);

            var groupCourses = await _dbContext.GroupCourses
                .Where(gc => gc.CampusCourseId == courseId)
                .ToListAsync();

            _dbContext.GroupCourses.RemoveRange(groupCourses);

            _dbContext.CampusCourses.Remove(course);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<GroupCourseDetailDTO>> GetUserCoursesAsync()
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var studentCourses = await _dbContext.CampusCourseStudents
                .Where(cs => cs.StudentId == currentUserId)
                .Select(cs => cs.CampusCourse)
                .ToListAsync();

            var teacherCourses = await _dbContext.CampusCourseTeachers
                .Where(ct => ct.TeacherId == currentUserId)
                .Select(ct => ct.CampusCourse)
                .ToListAsync();

            var allCourses = studentCourses
                .Concat(teacherCourses)
                .Distinct()
                .ToList();

            var courseDTOs = allCourses.Select(course => new GroupCourseDetailDTO
            {
                Id = course.Id,
                Name = course.Name,
                StartYear = course.StartYear,
                MaximumStudentsCount = course.MaximumStudentsCount,
                RemainingSlotsCount = course.MaximumStudentsCount - course.StudentsEnrolledCount,
                CourseStatus = course.Status,
                Semester = course.Semester
            }).ToList();

            return courseDTOs;
        }

        public async Task<CourseDetailDTO> EditStudentMarkAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.StudentCourseMarks)
                    .ThenInclude(sc => sc.Student)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new NotFoundException("Course not found.");

            var studentMark = course.StudentCourseMarks
                .FirstOrDefault(sm => sm.StudentId == studentId);

            if (studentMark == null)
                throw new NotFoundException("Student mark not found for the specified course.");

            switch (dto.MarkType)
            {
                case MarkType.Midterm:
                    studentMark.MidtermResult = dto.Mark;
                    break;
                case MarkType.Final:
                    studentMark.FinalResult = dto.Mark;
                    break;
                default:
                    throw new BadRequestException("Incorrect mark type");
            }

            _dbContext.StudentCourseMarks.Update(studentMark);
            await _dbContext.SaveChangesAsync();

            return new CourseDetailDTO
            {
                Id = course.Id,
                Name = course.Name,
                StartYear = course.StartYear,
                MaximumStudentsCount = course.MaximumStudentsCount,
                StudentsEnrolledCount = course.StudentsEnrolledCount,
                StudentsInQueueCount = course.StudentsInQueueCount,
                Requirements = course.Requirements,
                Annotations = course.Annotations,
                Status = course.Status,
                Semester = course.Semester,
                Students = course.StudentCourseMarks.Select(sm => new StudentInfoDTO
                {
                    Id = sm.StudentId,
                    Name = sm.Student.FullName,
                    Email = sm.Student.Email,
                    MidtermResult = sm.MidtermResult,
                    FinalResult = sm.FinalResult,
                }).ToList()
            };
        }

    }
}
