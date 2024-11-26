using CampusCourse.Security;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CampusCourse.Domain.Models.AuthModels
{
    public class UserRegisterModel
    {
        [MinLength(1)]
        public string FullName { get; set; }

        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Электронная почта обязательна.")]
        [EmailAddress(ErrorMessage = "Неверный формат электронной почты.")]
        public string Email { get; set; }

        [PasswordValidation(ErrorMessage = "Пароль должен быть не менее 6 символов и содержать заглавные, строчные буквы, цифры и специальные символы.")]
        public string Password { get; set; }

        [PasswordValidation(ErrorMessage = "Пароль должен быть не менее 6 символов и содержать заглавные, строчные буквы, цифры и специальные символы.")]
        public string ConfirmPassword { get; set; }
    }
}
