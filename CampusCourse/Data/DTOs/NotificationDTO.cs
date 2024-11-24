using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class NotificationDTO
    {
        public string Text { get; set; }

        public bool IsImportant { get; set; }
    }
}
