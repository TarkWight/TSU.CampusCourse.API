using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class AddTeacherToCourseModel
    {
        [Required]
        public Guid UserId { get; set; }
    }
}
