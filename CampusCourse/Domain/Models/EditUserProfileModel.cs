using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class EditUserProfileModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MinLength(1)]
        public string FullName { get; set; } = null!;

        [Required]
        public DateTime BirthDate { get; set; }
    }
}
