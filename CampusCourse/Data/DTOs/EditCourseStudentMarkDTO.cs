using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class EditCourseStudentMarkDTO
    {
        [Required]
        public MarkType MarkType { get; set; }

        [Required]
        public StudentMarks Mark { get; set; }
    }
}
