using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.User
{
    public class CampusCourseUser
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid CampusCourseId { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public User User { get; set; } = null!;
        public CampusCourse CampusCourse { get; set; } = null!;
    }
}
