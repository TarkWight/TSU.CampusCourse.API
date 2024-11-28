using CampusCourse.Data.DTOs;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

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

        // GET: api/groups
        [HttpGet]
        [SwaggerOperation(Summary = "Get list of all campus groups",
                          Description = "Retrieve all groups available in the campus.")]
        [ProducesResponseType(typeof(List<GroupDTO>), 200)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<List<GroupDTO>>> GetAllGroupsAsync()
        {
            _userContextHelper.GetCurrentUserId();
            var groups = await _groupRepository.GetAllAsync();

            var result = groups.Select(group => new GroupDTO
            {
                Id = group.Id,
                Name = group.Name
            }).ToList();

            return Ok(result);
        }

        // POST: api/groups
        [HttpPost]
        [SwaggerOperation(Summary = "Create a new campus group",
                          Description = "Create a new group in the campus with the provided details.")]
        [ProducesResponseType(typeof(GroupDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 500)]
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

            return Ok(new GroupDTO { Id = group.Id, Name = group.Name });
        }

        // PUT: api/groups/{id}
        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Edit campus group name",
                          Description = "Update the name of an existing campus group.")]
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

            var group = await _groupRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Group not found.");

            group.Name = dto.Name;
            await _groupRepository.SaveChangesAsync();

            return Ok(new GroupDTO { Id = group.Id, Name = group.Name });
        }

        // DELETE: api/groups/{id}
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete campus group",
                          Description = "Remove a campus group and its associated dependencies.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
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

        // GET: api/groups/{id}/courses
        [HttpGet("{id}/courses")]
        [SwaggerOperation(Summary = "Get courses in a campus group",
                          Description = "Retrieve all courses associated with a specific campus group.")]
        [ProducesResponseType(typeof(List<GroupCourseDetailDTO>), 200)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetGroupCoursesAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();
            var courses = await _groupRepository.GetGroupCoursesAsync(id);

            return Ok(courses);
        }
    }
}
