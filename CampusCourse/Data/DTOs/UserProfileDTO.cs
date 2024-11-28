using CampusCourse.Security;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class UserProfileDTO
    {
        [MinLength(1)]
        public string FullName { get; set; }

        [EmailAddress]
        [MinLength(1)]
        public string Email { get; set; }
        [Required]
        [BirthDateValidation]
        public DateTime BirthDate { get; set; }
    }
}
