using CampusCourse.Data.Enums;
using CampusCourse.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> GetTeacherReport(
            [FromQuery] Semesters? semester = null,
            [FromQuery] List<Guid>? campusGroupIds = null,
            [FromQuery] bool sortBySemester = false,
            [FromQuery] bool sortByGroups = false)
        {
            try
            {
                var report = await _reportService.GetReportAsync(semester, campusGroupIds, sortBySemester, sortByGroups);
                return Ok(report);
            }
            catch (Exception ex)
            {
                // Обработка ошибок, если необходимо
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }


}
