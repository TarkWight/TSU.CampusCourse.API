using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class EditCampusCourseRequirementsAndAnnotationsModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MinLength(1)]
        public string Requirements { get; set; } = null!;

        [Required]
        [MinLength(1)]
        public string Annotations { get; set; } = null!;
    }
}
