using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class UserLoginDTO
    { 
        [EmailAddress]
        [MinLength(1)]
        public string Email { get; set; } = null!;

        [MinLength(1)]
        public string Password { get; set; } = null!;
    }
}
