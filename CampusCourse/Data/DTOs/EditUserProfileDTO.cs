using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class EditUserProfileDTO
    {
        [Required]
        [MinLength(1)]
        public string FullName { get; set; } = null!;

        [Required]
        public DateTime BirthDate { get; set; }
    }
}
