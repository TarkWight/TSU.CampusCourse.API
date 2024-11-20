using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CampusCourse.Domain.Models
{
    public class UserRegisterModel
    {
        public string fullName { get; set; }
        public Date birthDate { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string confirmPassword { get; set; }
    }
}
