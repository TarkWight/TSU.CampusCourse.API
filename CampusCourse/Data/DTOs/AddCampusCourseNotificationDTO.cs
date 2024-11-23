using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class AddCampusCourseNotificationDTO
    {
        [MinLength(1)]
        public string Text { get; set; } = null!;

        public bool IsImportant { get; set; }
    }
}
