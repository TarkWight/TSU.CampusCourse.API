using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.EditModels
{
    public class EditCampusGroupModel
    {
        public Guid Id { get; set; }

        [MinLength(1)]
        public string Name { get; set; }
    }
}
