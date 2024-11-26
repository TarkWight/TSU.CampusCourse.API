using CampusCourse.Security;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.AuthModels
{
    public class UserLoginModel
    {
        [Required(ErrorMessage = "Электронная почта обязательна.")]
        [EmailAddress(ErrorMessage = "Неверный формат электронной почты.")]
        public string Email { get; set; }

        [PasswordValidation(ErrorMessage = "Пароль должен быть не менее 6 символов и содержать заглавные, строчные буквы, цифры и специальные символы.")]
        public string Password { get; set; }
    }
}
