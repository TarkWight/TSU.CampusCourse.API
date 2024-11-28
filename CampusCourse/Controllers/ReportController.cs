using CampusCourse.Data;
using CampusCourse.Data.DTOs.Report;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models;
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
            try
            {
                var query = from c in _dbContext.CampusCourses
                            join gc in _dbContext.GroupCourses on c.Id equals gc.CampusCourseId
                            join g in _dbContext.Groups on gc.GroupId equals g.Id
                            join t in _dbContext.Users on c.MainTeacherId equals t.Id
                            where c.MainTeacherId != null
                            select new { Course = c, Group = g, Teacher = t };

                if (semester.HasValue)
                {
                    query = query.Where(q => q.Course.Semester == semester.Value);
                }

                if (campusGroupIds != null && campusGroupIds.Any())
                {
                    query = query.Where(q => campusGroupIds.Contains(q.Group.Id));
                }

                var reportData = await query
                    .GroupBy(q => q.Teacher)
                    .Select(group => new TeacherReportDTO
                    {
                        FullName = group.Key.FullName,
                        Id = group.Key.Id,
                        CampusGroupReports = group.GroupBy(g => g.Group)
                            .Select(g => new CampusGroupReportDTO
                            {
                                Name = g.Key.Name,
                                Id = g.Key.Id,
                                AveragePassed = g.SelectMany(gc => gc.Course.StudentCourseMarks)
                                                 .Count(sm => sm.FinalResult == StudentMarks.Passed) / (double)g.Count(),
                                AverageFailed = g.SelectMany(gc => gc.Course.StudentCourseMarks)
                                                 .Count(sm => sm.FinalResult == StudentMarks.Failed) / (double)g.Count()
                            }).ToList()
                    })
                    .ToListAsync();

                if (sortBySemester && sortByGroups)
                {
                    reportData = reportData.OrderBy(r => semester).ThenBy(r => r.CampusGroupReports.Select(c => c.Name)).ToList();
                }
                else if (sortBySemester)
                {
                    reportData = reportData.OrderBy(r => semester).ToList();
                }
                else if (sortByGroups)
                {
                    reportData = reportData.OrderBy(r => r.CampusGroupReports.Select(c => c.Name)).ToList();
                }
                else
                {
                    reportData = reportData.OrderBy(r => r.FullName).ToList();
                }

                return Ok(reportData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
