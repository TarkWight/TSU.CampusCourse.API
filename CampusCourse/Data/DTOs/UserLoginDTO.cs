using CampusCourse.Security;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class UserLoginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [PasswordValidation]
        public string Password { get; set; }
    }
}
