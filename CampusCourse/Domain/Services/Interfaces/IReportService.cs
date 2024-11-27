using CampusCourse.Data.DTOs.Report;
using CampusCourse.Data.Enums;

namespace CampusCourse.Domain.Services.Interfaces
{
    public interface IReportService
    {
        Task<List<TeacherReportDTO>> GetReportAsync(
                                         Semesters? semester = null,
                                         List<Guid>? campusGroupIds = null,
                                         bool sortBySemester = false,
                                         bool sortByGroups = false);
    }
}
