using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.BaseModel
{
    public class CampusCourseStudents
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CampusCourseId { get; set; }
        public CampusCoursesModel CampusCourse { get; set; }
        public Guid StudentId { get; set; }
        public UserModel Student { get; set; }
    }
}
