using CampusCourse.Domain.Models.BaseModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.JoinTables
{
    public class GroupCourses
    {
        [Key]
        public Guid Id { get; set; }
        public Guid GroupId { get; set; }
        public Group Group { get; set; }
        public Guid CampusCourseId { get; set; }
        public CampusCourses CampusCourse { get; set; }
    }
}
