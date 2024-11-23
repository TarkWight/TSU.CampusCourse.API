using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class AddCampusCourseNotificationDTO
    {
        [Required]
        [MinLength(1)]
        public string Text { get; set; } = null!;

        [Required]
        public bool IsImportant { get; set; }
    }
}
