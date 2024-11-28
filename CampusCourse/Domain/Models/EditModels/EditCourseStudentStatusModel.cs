using CampusCourse.Data.Enums;

namespace CampusCourse.Domain.Models.EditModels
{
    public class EditCourseStudentStatusModel
    {
        public Guid CourseId { get; set; }

        public Guid StudentId { get; set; }

        public StudentStatuses Status { get; set; }
    }
}
