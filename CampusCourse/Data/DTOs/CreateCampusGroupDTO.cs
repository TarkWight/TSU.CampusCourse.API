using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class CreateCampusGroupDTO
    {
        [MinLength(1)]
        public string Name { get; set; } = null!;
    }
}
