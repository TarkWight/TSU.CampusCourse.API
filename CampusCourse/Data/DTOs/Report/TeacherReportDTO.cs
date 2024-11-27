namespace CampusCourse.Data.DTOs.Report
{
    public class TeacherReportDTO
    {
        public string FullName { get; set; }
        public Guid Id { get; set; }
        public List<CampusGroupReportDTO> CampusGroupReports { get; set; } = new();
    }
}
