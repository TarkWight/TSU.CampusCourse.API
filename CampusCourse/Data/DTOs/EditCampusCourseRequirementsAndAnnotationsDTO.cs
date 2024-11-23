using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class EditCampusCourseRequirementsAndAnnotationsDTO
    {
        [MinLength(1)]
        public string Requirements { get; set; } = null!;

        [MinLength(1)]
        public string Annotations { get; set; } = null!;
    }
}
