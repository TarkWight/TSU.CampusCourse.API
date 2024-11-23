using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class EditCampusGroupDTO
    {
        [Required]
        [MinLength(1)]
        public string Name { get; set; } = null!;
    }
}
