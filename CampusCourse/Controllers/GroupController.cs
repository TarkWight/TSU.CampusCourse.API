using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("api/groups")]
    public class GroupController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserContextHelper _userContextHelper;

        public GroupController(ApplicationDbContext dbContext, UserContextHelper userContextHelper)
        {
            _dbContext = dbContext;
            _userContextHelper = userContextHelper;
        }

        // GET: api/groups
        [HttpGet]
        [SwaggerOperation(Summary = "Get list of all campus groups", Description = "Retrieve all groups available in the campus.")]
        [ProducesResponseType(typeof(List<GroupDTO>), 200)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<List<GroupDTO>>> GetAllGroupsAsync()
        {
            _userContextHelper.GetCurrentUserId();

            var groups = await _dbContext.Groups.ToListAsync();
            var result = groups.Select(group => new GroupDTO { Id = group.Id, Name = group.Name }).ToList();

            return Ok(result);
        }

        // POST: api/groups
        [HttpPost]
        [SwaggerOperation(Summary = "Create a new campus group", Description = "Create a new group in the campus with the provided details.")]
        [ProducesResponseType(typeof(GroupDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<GroupDTO>> CreateGroupAsync([FromBody] CreateCampusGroupDTO dto)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = new Group { Id = Guid.NewGuid(), Name = dto.Name };
            await _dbContext.Groups.AddAsync(group);
            await _dbContext.SaveChangesAsync();

            return Ok(new GroupDTO { Id = group.Id, Name = group.Name });
        }

        // PUT: api/groups/{id}
        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Edit campus group name", Description = "Update the name of an existing campus group.")]
        [ProducesResponseType(typeof(GroupDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<GroupDTO>> EditGroupAsync(Guid id, [FromBody] EditCampusGroupDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = await _dbContext.Groups.FindAsync(id) ?? throw new NotFoundException("Group not found.");

            group.Name = dto.Name;
            await _dbContext.SaveChangesAsync();

            return Ok(new GroupDTO { Id = group.Id, Name = group.Name });
        }

        // DELETE: api/groups/{id}
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete campus group", Description = "Remove a campus group and its associated dependencies.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> DeleteGroupAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = await _dbContext.Groups.FindAsync(id) ?? throw new NotFoundException("Group not found.");

            await DeleteGroupWithDependenciesAsync(group);
            return NoContent();
        }

        // GET: api/groups/{id}/courses
        [HttpGet("{id}/courses")]
        [SwaggerOperation(Summary = "Get courses in a campus group", Description = "Retrieve all courses associated with a specific campus group.")]
        [ProducesResponseType(typeof(List<GroupCourseDetailDTO>), 200)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetGroupCoursesAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();

            var courses = await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == id)
                .Include(gc => gc.CampusCourse)
                .Select(gc => new GroupCourseDetailDTO
                {
                    Id = gc.CampusCourse.Id,
                    Name = gc.CampusCourse.Name,
                    StartYear = gc.CampusCourse.StartYear,
                    MaximumStudentsCount = gc.CampusCourse.MaximumStudentsCount,
                    RemainingSlotsCount = gc.CampusCourse.MaximumStudentsCount - gc.CampusCourse.StudentsEnrolledCount,
                    CourseStatus = gc.CampusCourse.Status,
                    Semester = gc.CampusCourse.Semester
                })
                .ToListAsync();

            return Ok(courses);
        }

        private async Task DeleteGroupWithDependenciesAsync(Group group)
        {
            var courseIds = await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == group.Id)
                .Select(gc => gc.CampusCourseId)
                .ToListAsync();

            if (courseIds.Any())
            {
                _dbContext.CampusCourseStudents.RemoveRange(
                    _dbContext.CampusCourseStudents.Where(cs => courseIds.Contains(cs.CampusCourseId))
                );

                _dbContext.CampusCourseTeachers.RemoveRange(
                    _dbContext.CampusCourseTeachers.Where(ct => courseIds.Contains(ct.CampusCourseId))
                );

                _dbContext.CampusCourseNotifications.RemoveRange(
                    _dbContext.CampusCourseNotifications.Where(cn => courseIds.Contains(cn.CampusCourseId))
                );

                _dbContext.StudentCourseMarks.RemoveRange(
                    _dbContext.StudentCourseMarks.Where(sm => courseIds.Contains(sm.CampusCourseId))
                );

                _dbContext.CampusCourses.RemoveRange(
                    _dbContext.CampusCourses.Where(c => courseIds.Contains(c.Id))
                );
            }

            _dbContext.GroupCourses.RemoveRange(
                _dbContext.GroupCourses.Where(gc => gc.GroupId == group.Id)
            );

            _dbContext.Groups.Remove(group);
            await _dbContext.SaveChangesAsync();
        }
    }
}
