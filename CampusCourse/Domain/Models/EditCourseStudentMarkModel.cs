using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class EditCourseStudentMarkModel
    {
        [Required]
        public Guid CourseId { get; set; }

        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public MarkType MarkType { get; set; }

        [Required]
        public StudentMarks Mark { get; set; }
    }
}
