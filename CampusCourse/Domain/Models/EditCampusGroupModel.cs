using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class EditCampusGroupModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MinLength(1)]
        public string Name { get; set; } = null!;
    }
}
