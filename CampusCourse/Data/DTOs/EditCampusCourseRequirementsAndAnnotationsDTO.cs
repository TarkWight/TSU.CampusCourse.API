using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class EditCampusCourseRequirementsAndAnnotationsDTO
    {
        [Required]
        [MinLength(1)]
        public string Requirements { get; set; } = null!;

        [Required]
        [MinLength(1)]
        public string Annotations { get; set; } = null!;
    }
}
