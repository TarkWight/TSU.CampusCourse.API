using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class AddCampusCourseNotificationModel
    {
        [Required]
        [MinLength(1)]
        public string Text { get; set; } = null!;

        [Required]
        public bool IsImportant { get; set; }
    }
}
