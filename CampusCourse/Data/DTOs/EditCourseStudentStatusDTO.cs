using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class EditCourseStudentStatusDTO
    {
        [Required]
        public StudentStatuses Status { get; set; }
    }
}
