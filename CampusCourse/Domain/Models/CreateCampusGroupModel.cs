using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class CreateCampusGroupModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MinLength(1)]
        public string Name { get; set; } = null!;
    }
}
