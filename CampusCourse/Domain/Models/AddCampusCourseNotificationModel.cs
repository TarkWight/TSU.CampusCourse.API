using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class AddCampusCourseNotificationModel
    {
        [MinLength(1)]
        public string Text { get; set; } = null!;

        public bool IsImportant { get; set; }
    }
}
