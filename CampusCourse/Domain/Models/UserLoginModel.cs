using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class UserLoginModel
    {
        [EmailAddress]
        [MinLength(1)]
        public string Email { get; set; } = null!;

        [MinLength(1)]
        public string Password { get; set; } = null!;
    }
}
