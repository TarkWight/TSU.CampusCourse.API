using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.EditModels
{
    public class EditUserProfileModel
    {
        public Guid Id { get; set; }

        [MinLength(1)]
        public string FullName { get; set; }

        public DateTime BirthDate { get; set; }
    }
}
