using CampusCourse.Data.Enums;

namespace CampusCourse.Domain.Models.EditModels
{
    public class EditCourseStudentMarkModel
    {
        public Guid CourseId { get; set; }

        public Guid StudentId { get; set; }

        public MarkType MarkType { get; set; }

        public StudentMarks Mark { get; set; }
    }
}
