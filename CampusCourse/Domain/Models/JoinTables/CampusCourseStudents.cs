using System.ComponentModel.DataAnnotations;
using CampusCourse.Domain.Models.BaseModel;

namespace CampusCourse.Domain.Models.JoinTables
{
    public class CampusCourseStudents
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CampusCourseId { get; set; }
        public CampusCourses CampusCourse { get; set; }
        public Guid StudentId { get; set; }
        public User Student { get; set; }
    }
}
