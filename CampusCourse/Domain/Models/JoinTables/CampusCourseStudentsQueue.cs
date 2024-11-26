using CampusCourse.Domain.Models.BaseModel;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.JoinTables
{
    public class CampusCourseStudentsQueue
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CampusCourseId { get; set; }
        public CampusCourses CampusCourse { get; set; }
        public Guid StudentId { get; set; }
        public User Student { get; set; }
    }
}
