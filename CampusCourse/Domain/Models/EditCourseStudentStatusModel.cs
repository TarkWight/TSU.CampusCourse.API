using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class EditCourseStudentStatusModel
    {
        [Required]
        public Guid CourseId { get; set; }

        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public StudentStatuses Status { get; set; }
    }
}
