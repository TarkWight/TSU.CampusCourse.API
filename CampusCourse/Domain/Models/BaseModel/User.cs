using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.User
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        public UserRole Role { get; set; }
        
        
        [EmailAddress]
        [MaxLength(255)]
        [MinLength(1)]

        public string Email { get; set; } = null!;

        
        [MaxLength(255)]
        [MinLength(6)]
        public string FullName { get; set; } = null!;

        
        [MaxLength(32)]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        public List<CampusCourse>? СampusCourses { get; set; }
    }
}
