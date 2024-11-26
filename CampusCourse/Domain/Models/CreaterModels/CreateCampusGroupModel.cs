using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.CreaterModels
{
    public class CreateCampusGroupModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [MinLength(1)]
        public string Name { get; set; }
    }
}
