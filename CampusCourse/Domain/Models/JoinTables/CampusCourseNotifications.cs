using CampusCourse.Domain.Models.BaseModel;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.JoinTables
{
    public class CampusCourseNotifications
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CampusCourseId { get; set; }
        public CampusCourses CampusCourse { get; set; }

        public Guid NotificationId { get; set; }
        public Notifications Notification { get; set; }
    }

}
