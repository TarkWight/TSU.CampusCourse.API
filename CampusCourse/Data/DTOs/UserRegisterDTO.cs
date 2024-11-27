using CampusCourse.Security;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class UserRegisterDTO
    {
        [MinLength(1)]
        public string FullName { get; set; }

        [Required]
        [BirthDateValidation]
        public DateTime BirthDate { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [PasswordValidation]
        public string Password { get; set; }

        [PasswordValidation]
        public string ConfirmPassword { get; set; }
    }
}
