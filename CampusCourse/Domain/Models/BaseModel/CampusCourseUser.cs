using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.User
{
    public class CampusCourseUser
    {
        [Key]
        public Guid Id { get; set; }

        
        public Guid UserId { get; set; }

        
        public Guid CampusCourseId { get; set; }

        
        public UserRole Role { get; set; }

        public User User { get; set; } = null!;
        public CampusCourse CampusCourse { get; set; } = null!;
    }
}
