using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.User
{
    public class CampusCourse
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MinLength(1)]
        public string Name { get; set; } = null!;

        [Required]
        [Range(2000, 2029)]
        public int StartYear { get; set; }

        [Required]
        [Range(1, 200)]
        public int MaximumStudentsCount { get; set; }

        [Required]
        public Semesters Semester { get; set; }

        [Required]
        [MinLength(1)]
        public string Requirements { get; set; } = null!;

        [Required]
        [MinLength(1)]
        public string Annotations { get; set; } = null!;

        [Required]
        public Guid MainTeacherId { get; set; }

        public List<CampusCourseUser>? CampusCourseUsers { get; set; }
    }
}
