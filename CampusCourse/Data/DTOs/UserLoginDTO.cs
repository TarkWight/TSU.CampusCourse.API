using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class UserLoginDTO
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
