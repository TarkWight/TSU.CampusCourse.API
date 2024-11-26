using System.ComponentModel.DataAnnotations;
using CampusCourse.Domain.Models.BaseModel;

namespace CampusCourse.Domain.Models.JoinTables
{
    public class CampusCourseTeachers
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CampusCourseId { get; set; }
        public CampusCourses CampusCourse { get; set; }
        public Guid TeacherId { get; set; }
        public User Teacher { get; set; }
    }
}
