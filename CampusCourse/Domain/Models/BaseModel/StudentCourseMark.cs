using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.BaseModel
{
    public class StudentCourseMark
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CampusCourseId { get; set; }
        public CampusCoursesModel CampusCourse { get; set; }

        public Guid StudentId { get; set; }
        public CampusCourseStudents Student { get; set; }

        public StudentStatuses Status { get; set; }

        public MarkType MidtermResult { get; set; }

        public StudentMarks FinalResult { get; set; }
    }
}
