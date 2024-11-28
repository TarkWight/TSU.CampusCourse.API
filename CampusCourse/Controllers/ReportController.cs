using CampusCourse.Data;
using CampusCourse.Data.DTOs.Report;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public ReportController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("teacher-report")]
        [Authorize]
        [SwaggerOperation(Summary = "Generate a report of teachers based on selected filters.")]
        [ProducesResponseType(typeof(List<TeacherReportDTO>), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 403)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> GetTeacherReport(
            [FromQuery] Semesters? semester = null,
            [FromQuery] List<Guid>? campusGroupIds = null,
            [FromQuery] bool sortBySemester = false,
            [FromQuery] bool sortByGroups = false)
        {


            var query = _dbContext.CampusCourses
                .Where(c => c.MainTeacherId != null)
                .Where(c => !semester.HasValue || c.Semester == semester.Value)
                .Join(_dbContext.GroupCourses, c => c.Id, gc => gc.CampusCourseId, (c, gc) => new { c, gc.GroupId })
                .Join(_dbContext.Groups, cg => cg.GroupId, g => g.Id, (cg, g) => new { cg.c, Group = g })
                .Join(_dbContext.Users, cgg => cgg.c.MainTeacherId, t => t.Id, (cgg, t) => new { cgg.c, cgg.Group, Teacher = t })
                .Where(cgg => campusGroupIds == null || !campusGroupIds.Any() || campusGroupIds.Contains(cgg.Group.Id))
                .Select(cgg => new
                {
                    TeacherId = cgg.Teacher.Id,
                    TeacherName = cgg.Teacher.FullName,
                    GroupId = cgg.Group.Id,
                    GroupName = cgg.Group.Name,
                    FinalResult = cgg.c.StudentCourseMarks.Select(sm => sm.FinalResult)
                })
                .AsEnumerable()
                .GroupBy(x => new { x.TeacherId, x.TeacherName, x.GroupId, x.GroupName })
                .Select(g => new
                {
                    g.Key.TeacherId,
                    g.Key.TeacherName,
                    g.Key.GroupId,
                    g.Key.GroupName,
                    AveragePassed = g.Average(x => x.FinalResult.Count(r => r == StudentMarks.Passed)),
                    AverageFailed = g.Average(x => x.FinalResult.Count(r => r == StudentMarks.Failed))
                })
                .OrderBy(x => x.TeacherName)
                .ToList();


            return Ok(query);
        }
    }
}
