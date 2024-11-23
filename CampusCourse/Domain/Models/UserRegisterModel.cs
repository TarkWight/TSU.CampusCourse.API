using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CampusCourse.Domain.Models
{
    public class UserRegisterModel
    {
        [Required]
        [MinLength(1)]
        public string FullName { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required]
        [EmailAddress]
        [MinLength(1)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(32, MinimumLength = 6)]
        public string Password { get; set; } = null!;

        [Required]
        [StringLength(32, MinimumLength = 6)]
        public string ConfirmPassword { get; set; } = null!;
    }
}
