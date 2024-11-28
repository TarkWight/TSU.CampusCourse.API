using CampusCourse.Data;
using CampusCourse.Data.DTOs.Report;
using CampusCourse.Data.Enums;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Security;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Domain.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserContextHelper _userContextHelper;

        public ReportService(ApplicationDbContext dbContext, UserContextHelper userContextHelper)
        {
            _dbContext = dbContext;
            _userContextHelper = userContextHelper;
        }

        public async Task<List<TeacherReportDTO>> GetReportAsync(Semesters? semester = null, List<Guid>? campusGroupIds = null, bool sortBySemester = false, bool sortByGroups = false)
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
          .GroupBy(x => new { x.TeacherId, x.TeacherName })
          .Select(g => new TeacherReportDTO
          {
              Id = g.Key.TeacherId,
              FullName = g.Key.TeacherName,
              CampusGroupReports = g.Select(x => new CampusGroupReportDTO
              {
                  Id = x.GroupId,
                  Name = x.GroupName,
                  AveragePassed = x.FinalResult.Count(r => r == StudentMarks.Passed) / (double)x.FinalResult.Count(),
                  AverageFailed = x.FinalResult.Count(r => r == StudentMarks.Failed) / (double)x.FinalResult.Count()
              }).ToList()
          })
          .OrderBy(x => x.FullName);

            var result = await query.ToListAsync();

            return result;
        }

    }
}
