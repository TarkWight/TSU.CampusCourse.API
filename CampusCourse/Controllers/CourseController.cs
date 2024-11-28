using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Models.JoinTables;
using CampusCourse.Domain.Services;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("courses")]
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
        [Authorize]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<CourseDetailDTO>> GetCourseDetails(Guid id)
        {
            return Ok(await _courseService.GetCourseDetailsAsync(id));
        }


        [HttpPost("{id}/sign-up")]
        [SwaggerOperation(Summary = "Sign up for a campus course",
                   Description = "Allows a user to sign up for a campus course if conditions are met (e.g., course is open, user is not a teacher of the course, course is not full).")]
        [Authorize]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> SignUpForCourse(Guid id)
        {
            await _courseService.SignUpForCourseAsync(id);
            return Ok();
        }


        [HttpPost("{id}/status")]
        [SwaggerOperation(Summary = "Edit course status",
                          Description = "Allows updating the status of a campus course by its ID.")]
        [Authorize]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> EditCourseStatus(Guid id, [FromBody] EditCourseStatusDTO dto)
        {  
            return Ok(await _courseService.EditCourseStatusAsync(id, dto));
        }


        [HttpPost("{id}/student-status/{studentId}")]
        [SwaggerOperation(Summary = "Edit student status in a course",
                          Description = "Allows updating the status of a student in a specific course by course and student IDs.")]
        [Authorize]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> EditStudentStatus(Guid id, Guid studentId, [FromBody] EditCourseStudentStatusDTO dto)
        {
            return Ok(await _courseService.EditStudentStatusAsync(id, studentId, dto));
        }



        [HttpPost("{id}/notifications")]
        [SwaggerOperation(Summary = "Create a notification for a course",
                          Description = "Creates a new notification for a specific course.")]
        [Authorize]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<CourseFullDetailDTO>> CreateNotification(Guid id, [FromBody] NotificationDTO dto)
        {
            return Ok(await _courseService.CreateNotificationAsync(id, dto));
        }


        [HttpPost("{id}/marks/{studentId}")]
        [SwaggerOperation(Summary = "Edit a student's mark for a course",
                          Description = "Allows editing of a student's mark (midterm or final) for a specific course.")]
        [Authorize]
        [ProducesResponseType(typeof(CourseDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<ActionResult<CourseDetailDTO>> EditStudentMark(Guid id, Guid studentId, [FromBody] EditCourseStudentMarkDTO dto)
        {
            return Ok(await _courseService.EditStudentMarkAsync(id, studentId, dto));
        }


        [HttpPost("/groups/{id}")]
        [SwaggerOperation(Summary = "Create a campus course for a group",
                          Description = "Creates a new campus course and associates it with the specified group.")]
        [Authorize]
        [ProducesResponseType(typeof(List<GroupCourseDetailDTO>), 200)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<ActionResult<List<GroupDTO>>> CreateCourseForGroup(Guid id, [FromBody] CreateCampusCourseDTO dto)
        {
            return Ok(await _courseService.CreateCourseForGroupAsync(id, dto));
        }


        [HttpPut("{id}/requirements-and-annotations")]
        [SwaggerOperation(Summary = "Edit course requirements and annotations",
                          Description = "Updates the requirements and annotations for the specified course.")]
        [Authorize]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<ActionResult<CourseFullDetailDTO>> EditRequirementsAndAnnotations(Guid id, [FromBody] EditCampusCourseRequirementsAndAnnotationsDTO dto)
        {
            return Ok(await _courseService.EditRequirementsAndAnnotationsAsync(id, dto));
        }


        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Edit campus course details",
                   Description = "Updates the details of a specified campus course.")]
        [Authorize]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<ActionResult<CourseFullDetailDTO>> EditCampusCourse(Guid id, [FromBody] EditCampusCourseDTO dto)
        { 
            return Ok(await _courseService.EditCampusCourseAsync(id, dto));
        }


        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete a campus course",
                          Description = "Deletes a specified campus course along with its related students, teachers, marks, notifications, and group associations.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<IActionResult> DeleteCampusCourse(Guid id)
        {
            await _courseService.DeleteCampusCourseAsync(id);
            return NoContent();
        }


        [HttpPost("{id}/teachers")]
        [SwaggerOperation(Summary = "Assign a teacher to a course",
                  Description = "Adds a teacher to the specified course if they are not already assigned.")]
        [Authorize]
        [ProducesResponseType(typeof(CourseFullDetailDTO), 200)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 409)]
        public async Task<ActionResult<CourseFullDetailDTO>> AddTeacherToCourse(Guid id, [FromBody] AddTeacherToCourseDTO dto)
        {
            return Ok(await _courseService.AddTeacherToCourseAsync(id, dto));
        }

        [HttpGet("my")]
        [SwaggerOperation(Summary = "Get courses assigned to the current user (either as student or teacher)")]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(List<GroupCourseDetailDTO>))]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetMyCourses()
        {

            return Ok(await _courseService.GetUserCoursesAsync());
        }

        [HttpGet("teaching")]
        [SwaggerOperation(Summary = "Get courses where the current user is teaching")]
        [Authorize]
        [ProducesResponseType(typeof(List<GroupCourseDetailDTO>), 200)]
        [ProducesResponseType(typeof(Response), 404)]
        public async Task<ActionResult<List<GroupCourseDetailDTO>>> GetTeachingCourses()
        {
            return Ok(await _courseService.GetTeachingCoursesAsync());
        }   
    }
}
