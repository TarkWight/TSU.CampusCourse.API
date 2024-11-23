using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.User
{
    public class CampusCourse
    {
        [Key]
        public Guid Id { get; set; }

        
        [MinLength(1)]
        public string Name { get; set; } = null!;

        
        [Range(2000, 2029)]
        public int StartYear { get; set; }

        
        [Range(1, 200)]
        public int MaximumStudentsCount { get; set; }

        
        public Semesters Semester { get; set; }

        
        [MinLength(1)]
        public string Requirements { get; set; } = null!;

        
        [MinLength(1)]
        public string Annotations { get; set; } = null!;

        
        public Guid MainTeacherId { get; set; }

        public List<CampusCourseUser>? CampusCourseUsers { get; set; }
    }
}
