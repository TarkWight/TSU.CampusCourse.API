using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class EditCampusCourseRequirementsAndAnnotationsModel
    {
        
        public Guid Id { get; set; }

        
        [MinLength(1)]
        public string Requirements { get; set; } = null!;

        
        [MinLength(1)]
        public string Annotations { get; set; } = null!;
    }
}
