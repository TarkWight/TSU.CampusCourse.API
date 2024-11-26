using CampusCourse.Domain.Models.JoinTables;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.BaseModel
{
    public class Group
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<GroupCourses> GroupCourses { get; set; }
    }
}
