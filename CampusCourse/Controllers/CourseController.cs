using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Models.JoinTables;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("courses")]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserContextHelper _userContextHelper;

        public CourseController(ApplicationDbContext dbContext, UserContextHelper userContextHelper)
        {
            _dbContext = dbContext;
            _userContextHelper = userContextHelper;
        }


        [HttpGet("{id}/details")]
        [SwaggerOperation(Summary = "Get campus course's detailed info",
                          Description = "Retrieve detailed information about a campus course by its ID.")]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<CourseDetailDTO>> GetCourseDetails(Guid id)
        {
            var result = await GetCourseDetailsAsync(id);
            return Ok(result);
        }


        [HttpPost("{id}/sign-up")]
        [SwaggerOperation(Summary = "Sign up for a campus course",
                   Description = "Allows a user to sign up for a campus course if conditions are met (e.g., course is open, user is not a teacher of the course, course is not full).")]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> SignUpForCourse(Guid id)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();
            var course = await GetCourseWithRelationsAsync(id);

            if (course.Status != CourseStatuses.OpenForAssigning)
                throw new BadRequestException("The course is closed for new applications.");

            if (course.CampusCourseStudents.Any(cs => cs.StudentId == currentUserId))
                throw new BadRequestException("You are already signed up for this course.");

            if (course.CampusCourseTeachers.Any(ct => ct.TeacherId == currentUserId))
                throw new BadRequestException("You cannot sign up for a course you are teaching.");

            if (course.StudentsEnrolledCount >= course.MaximumStudentsCount)
                throw new BadRequestException("The course is full.");

            if (course.StudentsInQueueCount >= course.MaximumStudentsCount)
                throw new BadRequestException("The queue is full.");

            var studentMarks = new StudentCourseMarks
            {
                Id = Guid.NewGuid(),
                CampusCourseId = id,
                StudentId = currentUserId,
                Status = StudentStatuses.InQueue,
                MidtermResult = StudentMarks.NotDefined,
                FinalResult = StudentMarks.NotDefined
            };
            _dbContext.StudentCourseMarks.Add(studentMarks);

            var studentInCourse = new CampusCourseStudents
            {
                Id = Guid.NewGuid(),
                CampusCourseId = id,
                StudentId = currentUserId
            };
            _dbContext.CampusCourseStudents.Add(studentInCourse);
            course.StudentsInQueueCount++;

            await _dbContext.SaveChangesAsync();
            return Ok();
        }


        [HttpPost("{id}/status")]
        [SwaggerOperation(Summary = "Edit course status",
                          Description = "Allows updating the status of a campus course by its ID.")]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> EditCourseStatus(Guid id, [FromBody] EditCourseStatusDTO dto)
        {
            var course = await GetCourseWithRelationsAsync(id, includeNotifications: true);

            course.Status = dto.Status;

            _dbContext.CampusCourses.Update(course);
            await _dbContext.SaveChangesAsync();

            var result = await GetCourseDetailsAsync(id);
            return Ok(result);
        }


        [HttpPost("{id}/student-status/{studentId}")]
        [SwaggerOperation(Summary = "Edit student status in a course",
                          Description = "Allows updating the status of a student in a specific course by course and student IDs.")]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> EditStudentStatus(Guid id, Guid studentId, [FromBody] EditCourseStudentStatusDTO dto)
        {
            var course = await GetCourseWithRelationsAsync(id);

            var studentMark = course.StudentCourseMarks.FirstOrDefault(scm => scm.StudentId == studentId);
            if (studentMark == null)
                throw new NotFoundException("Student not found in this course.");

            bool wasInQueue = studentMark.Status == StudentStatuses.InQueue;
            studentMark.Status = dto.Status;

            if (dto.Status == StudentStatuses.InQueue && !wasInQueue)
                course.StudentsInQueueCount++;
            else if (wasInQueue && dto.Status != StudentStatuses.InQueue)
                course.StudentsInQueueCount--;

            await _dbContext.SaveChangesAsync();
            var result = await GetCourseDetailsAsync(id);
            return Ok(result);
        }



        [HttpPost("{id}/notifications")]
        [SwaggerOperation(Summary = "Create a notification for a course",
                          Description = "Creates a new notification for a specific course.")]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<CourseFullDetailDTO>> CreateNotification(Guid id, [FromBody] NotificationDTO dto)
        {
            var course = await GetCourseWithRelationsAsync(id, includeNotifications: true);

            var notification = new Notifications
            {
                Id = Guid.NewGuid(),
                Text = dto.Text,
                IsImportant = dto.IsImportant,
            };

            _dbContext.Notifications.Add(notification);
            _dbContext.CampusCourseNotifications.Add(new CampusCourseNotifications
            {
                Id = Guid.NewGuid(),
                CampusCourseId = course.Id,
                NotificationId = notification.Id
            });

            await _dbContext.SaveChangesAsync();
            var result = await GetCourseDetailsAsync(id);
            return Ok(result);
        }


        [HttpPost("{id}/marks/{studentId}")]
        [SwaggerOperation(Summary = "Edit a student's mark for a course",
                          Description = "Allows editing of a student's mark (midterm or final) for a specific course.")]
        [ProducesResponseType(typeof(CourseDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<CourseDetailDTO>> EditStudentMark(Guid id, Guid studentId, [FromBody] EditCourseStudentMarkDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.StudentCourseMarks)
                    .ThenInclude(sc => sc.Student)
                .FirstOrDefaultAsync(c => c.Id == id);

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

            var result = new CourseDetailDTO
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

            return Ok(result);
        }


        [HttpPost("/groups/{groupId}")]
        [SwaggerOperation(Summary = "Create a campus course for a group",
                          Description = "Creates a new campus course and associates it with the specified group.")]
        [ProducesResponseType(typeof(List<GroupCourseDetailDTO>), 200)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<ActionResult<List<GroupDTO>>> CreateCourseForGroup(Guid groupId, [FromBody] CreateCampusCourseDTO dto)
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

            var result = groupCourses.Select(gc => new GroupCourseDetailDTO
            {
                Id = gc.CampusCourse.Id,
                Name = gc.CampusCourse.Name,
                StartYear = gc.CampusCourse.StartYear,
                MaximumStudentsCount = gc.CampusCourse.MaximumStudentsCount,
                RemainingSlotsCount = gc.CampusCourse.MaximumStudentsCount - gc.CampusCourse.StudentsEnrolledCount,
                CourseStatus = gc.CampusCourse.Status,
                Semester = gc.CampusCourse.Semester
            }).ToList();

            return Ok(result);
        }


        [HttpPut("{id}/requirements-and-annotations")]
        [SwaggerOperation(Summary = "Edit course requirements and annotations",
                          Description = "Updates the requirements and annotations for the specified course.")]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<ActionResult<CourseFullDetailDTO>> EditRequirementsAndAnnotations(Guid id, [FromBody] EditCampusCourseRequirementsAndAnnotationsDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers)
                    .ThenInclude(ct => ct.Teacher)
                .Include(c => c.StudentCourseMarks)
                    .ThenInclude(sc => sc.Student)
                .Include(c => c.CampusCourseNotifications)
                    .ThenInclude(ccn => ccn.Notification)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                throw new NotFoundException("Course not found.");

            course.Requirements = dto.Requirements;
            course.Annotations = dto.Annotations;

            _dbContext.CampusCourses.Update(course);
            await _dbContext.SaveChangesAsync();

            var result = await GetCourseDetailsAsync(id);
            return Ok(result);
        }


        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Edit campus course details",
                   Description = "Updates the details of a specified campus course.")]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<ActionResult<CourseFullDetailDTO>> EditCampusCourse(Guid id, [FromBody] EditCampusCourseDTO dto)
        {
            var course = await GetCourseWithRelationsAsync(id, includeNotifications: true);

            course.Name = dto.Name;
            course.StartYear = dto.StartYear;
            course.MaximumStudentsCount = dto.MaximumStudentsCount;
            course.Semester = dto.Semester;
            course.Requirements = dto.Requirements;
            course.Annotations = dto.Annotations;
            course.MainTeacherId = dto.MainTeacherId;

            _dbContext.CampusCourses.Update(course);
            await _dbContext.SaveChangesAsync();

            var result = await GetCourseDetailsAsync(id);
            return Ok(result);
        }


        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete a campus course",
                          Description = "Deletes a specified campus course along with its related students, teachers, marks, notifications, and group associations.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<IActionResult> DeleteCampusCourse(Guid id)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseStudents)
                .Include(c => c.CampusCourseTeachers)
                .Include(c => c.StudentCourseMarks)
                .Include(c => c.CampusCourseNotifications)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                throw new NotFoundException("Course not found.");

            _dbContext.CampusCourseStudents.RemoveRange(course.CampusCourseStudents);
            _dbContext.CampusCourseTeachers.RemoveRange(course.CampusCourseTeachers);
            _dbContext.StudentCourseMarks.RemoveRange(course.StudentCourseMarks);
            _dbContext.CampusCourseNotifications.RemoveRange(course.CampusCourseNotifications);

            var groupCourses = await _dbContext.GroupCourses
                .Where(gc => gc.CampusCourseId == id)
                .ToListAsync();

            _dbContext.GroupCourses.RemoveRange(groupCourses);

            _dbContext.CampusCourses.Remove(course);

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }


        [HttpPost("{id}/teachers")]
        [SwaggerOperation(Summary = "Assign a teacher to a course",
                  Description = "Adds a teacher to the specified course if they are not already assigned.")]
        [ProducesResponseType(200, Type = typeof(CourseFullDetailDTO))]
        [ProducesResponseType(404, Type = typeof(string))]
        [ProducesResponseType(409, Type = typeof(string))]
        public async Task<ActionResult<CourseFullDetailDTO>> AddTeacherToCourse(Guid id, [FromBody] AddTeacherToCourseDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers)
                    .ThenInclude(ct => ct.Teacher)
                .Include(c => c.StudentCourseMarks)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                throw new NotFoundException($"Course not found.");

            var teacher = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == dto.TeacherId);

            if (teacher == null)
                throw new NotFoundException($"Teacher not found.");

            if (course.CampusCourseTeachers.Any(t => t.TeacherId == dto.TeacherId))
                throw new ConflictException($"Teacher is already assigned to the course.");


            var campusCourseTeacher = new CampusCourseTeachers
            {
                CampusCourseId = id,
                TeacherId = dto.TeacherId
            };

            course.CampusCourseTeachers.Add(campusCourseTeacher);

            await _dbContext.SaveChangesAsync();

            var result = await GetCourseDetailsAsync(id);
            return Ok(result);
        }

        [HttpGet("my")]
        [SwaggerOperation(Summary = "Get courses assigned to the current user (either as student or teacher)")]
        [ProducesResponseType(200, Type = typeof(List<GroupCourseDetailDTO>))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetMyCourses()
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

            var result = allCourses.Select(course => new GroupCourseDetailDTO
            {
                Id = course.Id,
                Name = course.Name,
                StartYear = course.StartYear,
                MaximumStudentsCount = course.MaximumStudentsCount,
                RemainingSlotsCount = course.MaximumStudentsCount - course.StudentsEnrolledCount,
                CourseStatus = course.Status,
                Semester = course.Semester
            }).ToList();
            return Ok(result);
        }

        [HttpGet("teaching")]
        [SwaggerOperation(Summary = "Get courses where the current user is teaching")]
        [ProducesResponseType(200, Type = typeof(List<GroupCourseDetailDTO>))]
        [ProducesResponseType(404, Type = typeof(string))]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetTeachingCourses()
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var teachingCourses = await _dbContext.CampusCourseTeachers
                .Where(cct => cct.TeacherId == currentUserId)
                .Select(cct => new GroupCourseDetailDTO
                {
                    Id = cct.CampusCourse.Id,
                    Name = cct.CampusCourse.Name,
                    StartYear = cct.CampusCourse.StartYear,
                    MaximumStudentsCount = cct.CampusCourse.MaximumStudentsCount,
                    RemainingSlotsCount = cct.CampusCourse.MaximumStudentsCount - cct.CampusCourse.StudentsEnrolledCount,
                    CourseStatus = cct.CampusCourse.Status,
                    Semester = cct.CampusCourse.Semester
                })
                .ToListAsync();

            if (!teachingCourses.Any())
                return Ok(new List<GroupCourseDetailDTO>());

            return Ok(teachingCourses);
        }


        private async Task<CourseFullDetailDTO> GetCourseDetailsAsync(Guid id)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var course = await _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers)
                    .ThenInclude(t => t.Teacher)
                .Include(c => c.StudentCourseMarks)
                    .ThenInclude(sc => sc.Student)
                .Include(c => c.CampusCourseNotifications)
                    .ThenInclude(ccn => ccn.Notification)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                throw new NotFoundException($"Course with ID {id} not found.");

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

        private async Task<CampusCourses> GetCourseWithRelationsAsync(Guid id, bool includeNotifications = false)
        {
            var query = _dbContext.CampusCourses
                .Include(c => c.CampusCourseTeachers)
                .Include(c => c.StudentCourseMarks);

            if (includeNotifications)
            {
                query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<CampusCourses, List<StudentCourseMarks>>)query.Include(c => c.CampusCourseNotifications)
                             .ThenInclude(ccn => ccn.Notification);
            }

            var course = await query.FirstOrDefaultAsync(c => c.Id == id);
            if (course == null)
                throw new NotFoundException("Course not found.");
            
            return course;
        }
    }
}
