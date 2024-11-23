using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class EditUserProfileDTO
    {
        [MinLength(1)]
        public string FullName { get; set; } = null!;

        public DateTime BirthDate { get; set; }
    }
}
