using CampusCourse.Data.Enums;

namespace CampusCourse.Data.DTOs
{
    public class EditCourseStudentMarkDTO
    {
        public MarkType MarkType { get; set; }

        public StudentMarks Mark { get; set; }
    }
}
