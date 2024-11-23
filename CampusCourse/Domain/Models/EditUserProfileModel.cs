using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class EditUserProfileModel
    {
        public Guid Id { get; set; }

        [MinLength(1)]
        public string FullName { get; set; } = null!;

        public DateTime BirthDate { get; set; }
    }
}
