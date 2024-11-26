using CampusCourse.Data.Enums;
using System.Diagnostics.Contracts;

namespace CampusCourse.Data.DTOs
{
    public class CourseFullDetailDTO : CourseDetailDTO
    {
        public List<TeacherInfoDTO> Teachers { get; set; }
        public List<NotificationDTO>? Notifications { get; set; }
    }
}
