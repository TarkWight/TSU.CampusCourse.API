using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CampusCourse.Domain.Models
{
    public class UserRegisterModel
    {
        [MinLength(1)]
        public string FullName { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [EmailAddress]
        [MinLength(1)]
        public string Email { get; set; } = null!;

        [StringLength(32, MinimumLength = 6)]
        public string Password { get; set; } = null!;

        [StringLength(32, MinimumLength = 6)]
        public string ConfirmPassword { get; set; } = null!;
    }
}
