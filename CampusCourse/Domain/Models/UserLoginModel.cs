using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class UserLoginModel
    {
        [Required]
        [EmailAddress]
        [MinLength(1)]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(1)]
        public string Password { get; set; } = null!;
    }
}
