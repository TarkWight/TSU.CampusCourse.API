using CampusCourse.Data.DTOs.Report;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("teacher-report")]
        [Authorize]
        [SwaggerOperation(Summary = "Generate a report of teachers based on selected filters.")]
        [Authorize]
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
            return Ok(await _reportService.GetReportAsync(semester, campusGroupIds, sortBySemester, sortByGroups));
        }
    }
}
