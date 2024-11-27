using Microsoft.AspNetCore.Mvc;
using CampusCourse.Data.DTOs;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Swashbuckle.AspNetCore.Annotations;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Data.Enums;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }


        [HttpGet("{id}/details")]
        [SwaggerOperation(Summary = "Get campus course's detailed info",
                          Description = "Retrieve detailed information about a campus course by its ID.")]
        [ProducesResponseType(typeof(CourseDetailDTO), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<CourseDetailDTO>> GetCourseDetails(Guid id)
        {
            var result = await _courseService.GetCourseDetailsAsync(id);
            return Ok(result);
        }

        // POST: /courses/{id}/sign-up
        [HttpPost("{id}/sign-up")]
        public async Task<IActionResult> SignUpForCourse(Guid id)
        {
            await _courseService.SignUpForCourseAsync(id);
            return Ok();
        }

        // POST: /courses/{id}/status
        [HttpPost("{id}/status")]
        public async Task<IActionResult> EditCourseStatus(Guid id, [FromBody] EditCourseStatusDTO dto)
        {
            var result = await _courseService.EditCourseStatusAsync(id, dto);
            return Ok(result);
        }

        // POST: /courses/{id}/student-status/{studentId}
        [HttpPost("{id}/student-status/{studentId}")]
        public async Task<IActionResult> EditStudentStatus(Guid id, Guid studentId, [FromBody] EditCourseStudentStatusDTO dto)
        {
            var result = await _courseService.EditStudentStatusAsync(id, studentId, dto);
            return Ok(result);
        }

        // POST: /courses/{id}/notifications
        [HttpPost("{id}/notifications")]
        public async Task<ActionResult<CourseFullDetailDTO>> CreateNotification(Guid id, [FromBody] NotificationDTO dto)
        {
            var result = await _courseService.CreateNotificationAsync(id, dto);
            return Ok(result);
        }

        // POST: /courses/{id}/marks/{studentId}
        [HttpPost("{id}/marks/{studentId}")]
        public async Task<ActionResult<CourseDetailDTO>> EditStudentMark(Guid id, Guid studentId, [FromBody] EditCourseStudentMarkDTO dto)
        {
            var result = await _courseService.EditStudentMarkAsync(id, studentId, dto);
            return Ok(result);
        }

        // POST: /groups/{groupId}
        [HttpPost("/groups/{groupId}")]
        public async Task<ActionResult<List<GroupDTO>>> CreateCourseForGroup(Guid groupId, [FromBody] CreateCampusCourseDTO dto)
        {
            var result = await _courseService.CreateCourseForGroupAsync(groupId, dto);
            return Ok(result);
        }

        // PUT: /courses/{id}/requirements-and-annotations
        [HttpPut("{id}/requirements-and-annotations")]
        public async Task<ActionResult<CourseFullDetailDTO>> EditRequirementsAndAnnotations(Guid id, [FromBody] EditCampusCourseRequirementsAndAnnotationsDTO dto)
        {
            var result = await _courseService.EditRequirementsAndAnnotationsAsync(id, dto);
            return Ok(result);
        }

        // PUT: /courses/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<CourseFullDetailDTO>> EditCampusCourse(Guid id, [FromBody] EditCampusCourseDTO dto)
        {
            var result = await _courseService.EditCampusCourseAsync(id, dto);
            return Ok(result);
        }

        // DELETE: /courses/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCampusCourse(Guid id)
        {
            await _courseService.DeleteCampusCourseAsync(id);
            return NoContent();
        }

        // POST: /courses/{id}/teachers
        [HttpPost("{id}/teachers")]
        public async Task<ActionResult<CourseFullDetailDTO>> AddTeacherToCourse(Guid id, [FromBody] AddTeacherToCourseDTO dto)
        {
            var result = await _courseService.AddTeacherToCourseAsync(id, dto);
            return Ok(result);
        }

        // GET: /courses/my
        [HttpGet("my")]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetMyCourses()
        {
            var result = await _courseService.GetUserCoursesAsync();
            return Ok(result);
        }

        // GET: /courses/teaching
        [HttpGet("teaching")]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetTeachingCourses()
        {
            var result = await _courseService.GetTeachingCoursesAsync();
            return Ok(result);
        }
    }
}
