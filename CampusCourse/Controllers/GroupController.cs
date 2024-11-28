using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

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

        // GET: api/groups
        [HttpGet]
        [SwaggerOperation(Summary = "Get list of all campus groups", Description = "Retrieve all groups available in the campus.")]
        [Authorize]
        [ProducesResponseType(typeof(List<GroupDTO>), 200)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<List<GroupDTO>>> GetAllGroupsAsync()
        {
            return Ok(await _groupService.GetAllGroupsAsync());
        }

        // POST: api/groups
        [HttpPost]
        [SwaggerOperation(Summary = "Create a new campus group", Description = "Create a new group in the campus with the provided details.")]
        [Authorize]
        [ProducesResponseType(typeof(GroupDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<GroupDTO>> CreateGroupAsync([FromBody] CreateCampusGroupDTO dto)
        {
            return Ok(await _groupService.CreateGroupAsync(dto));
        }

        // PUT: api/groups/{id}
        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Edit campus group name", Description = "Update the name of an existing campus group.")]
        [Authorize]
        [ProducesResponseType(typeof(GroupDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<GroupDTO>> EditGroupAsync(Guid id, [FromBody] EditCampusGroupDTO dto)
        {
            return Ok(await _groupService.EditGroupAsync(id, dto));
        }

        // DELETE: api/groups/{id}
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete campus group", Description = "Remove a campus group and its associated dependencies.")]
        [Authorize]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> DeleteGroupAsync(Guid id)
        {
            await _groupService.DeleteGroupAsync(id);
            return NoContent();
        }

        // GET: api/groups/{id}/courses
        [HttpGet("{id}/courses")]
        [SwaggerOperation(Summary = "Get courses in a campus group", Description = "Retrieve all courses associated with a specific campus group.")]
        [Authorize]
        [ProducesResponseType(typeof(List<GroupCourseDetailDTO>), 200)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetGroupCoursesAsync(Guid id)
        {
           

            return Ok(await _groupService.GetGroupCoursesAsync(id));
        }
    }
}
