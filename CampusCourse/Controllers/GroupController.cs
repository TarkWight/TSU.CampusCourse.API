using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Data.DTOs;
using Microsoft.AspNetCore.Mvc;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Security;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Middleware.Exception;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("api/groups")]
    public class GroupController : ControllerBase
    {
        private readonly IGroupRepository _groupRepository;
        private readonly UserContextHelper _userContextHelper;

        public GroupController(IGroupRepository groupRepository, UserContextHelper userContextHelper)
        {
            _groupRepository = groupRepository;
            _userContextHelper = userContextHelper;
        }

        // GET /groups
        /// <summary>
        /// Get list of all campus groups.
        /// </summary>
        /// <returns>List of groups.</returns>
        [HttpGet]
        public async Task<ActionResult<List<GroupDTO>>> GetAllGroupsAsync()
        {
            _userContextHelper.GetCurrentUserId();
            var groups = await _groupRepository.GetAllAsync();

            groups.Select(group => new GroupDTO
            {
                Id = group.Id,
                Name = group.Name
            }).ToList();

            return Ok(groups);
        }

        // POST /groups
        /// <summary>
        /// Create a new campus group.
        /// </summary>
        /// <param name="dto">Group creation data.</param>
        /// <returns>Created group details.</returns>
        [HttpPost]
        public async Task<ActionResult<GroupDTO>> CreateGroupAsync([FromBody] CreateCampusGroupDTO dto)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = new Group
            {
                Id = Guid.NewGuid(),
                Name = dto.Name
            };

            await _groupRepository.AddAsync(group);
            await _groupRepository.SaveChangesAsync();


            return Ok(group);
        }

        // PUT /groups/{id}
        /// <summary>
        /// Edit campus group name.
        /// </summary>
        /// <param name="id">Group ID.</param>
        /// <param name="dto">Group editing data.</param>
        /// <returns>Updated group details.</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<GroupDTO>> EditGroupAsync(Guid id, [FromBody] EditCampusGroupDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = await _groupRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Group not found.");

            group.Name = dto.Name;

            await _groupRepository.SaveChangesAsync();

            return Ok(group);
        }

        // DELETE /groups/{id}
        /// <summary>
        /// Delete campus group by ID.
        /// </summary>
        /// <param name="id">Group ID.</param>
        /// <returns>No content.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGroupAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = await _groupRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Group not found.");

            await _groupRepository.DeleteGroupWithDependenciesAsync(group);
            await _groupRepository.SaveChangesAsync();

            return NoContent();
        }

        // GET /groups/{id}
        /// <summary>
        /// Get list of courses in the campus group.
        /// </summary>
        /// <param name="id">Group ID.</param>
        /// <returns>List of group courses.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetGroupCoursesAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();
            var courses = await _groupRepository.GetGroupCoursesAsync(id);

            return Ok(courses);
        }
    }
}
