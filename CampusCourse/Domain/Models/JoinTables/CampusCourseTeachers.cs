using System.ComponentModel.DataAnnotations;
using CampusCourse.Domain.Models.BaseModel;

namespace CampusCourse.Domain.Models.JoinTables
{
    public class CampusCourseTeachers
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CampusCourseId { get; set; }
        public CampusCoursesModel CampusCourse { get; set; }
        public Guid TeacherId { get; set; }
        public UserModel Teacher { get; set; }
    }
}
