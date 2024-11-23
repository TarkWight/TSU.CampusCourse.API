using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.BaseModel
{
    public class UserModel
    {
        [Key]
        public Guid Id { get; set; }
        public UserRole Role { get; set; }

        public string Email { get; set; }

        public string FullName { get; set; }

        public string Password { get; set; }

        public DateTime BirthDate { get; set; }

    }
}
