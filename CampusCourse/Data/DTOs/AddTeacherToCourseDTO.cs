using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class AddTeacherToCourseDTO
    {
        [Required]
        public Guid UserId { get; set; }
    }
}
