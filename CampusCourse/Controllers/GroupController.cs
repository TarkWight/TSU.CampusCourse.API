using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Data.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("api/groups")]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        // GET /groups
        /// <summary>
        /// Get list of all campus groups.
        /// </summary>
        /// <returns>List of groups.</returns>
        [HttpGet]
        public async Task<ActionResult<List<GroupDTO>>> GetAllGroupsAsync()
        {
            var groups = await _groupService.GetAllGroupsAsync();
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
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var group = await _groupService.CreateGroupAsync(dto);
            return CreatedAtAction(nameof(GetAllGroupsAsync), new { id = group.Id }, group);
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

            var updatedGroup = await _groupService.EditGroupAsync(id, dto);
            return Ok(updatedGroup);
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
            await _groupService.DeleteGroupAsync(id);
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
            var courses = await _groupService.GetGroupCoursesAsync(id);
            return Ok(courses);
        }
    }
}
