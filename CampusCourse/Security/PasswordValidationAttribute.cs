using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CampusCourse.Security
{
    public class PasswordValidationAttribute : ValidationAttribute
    {
        private const int MinLength = 8;

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            var password = value as string;

            if (string.IsNullOrWhiteSpace(password))
                return new ValidationResult("Пароль обязателен.");

            var checks = new (string Pattern, string ErrorMessage)[]
            {
                (@"[A-Z]", "Пароль должен содержать хотя бы одну заглавную букву."),
                (@"[a-z]", "Пароль должен содержать хотя бы одну строчную букву."),
                (@"[0-9]", "Пароль должен содержать хотя бы одну цифру."),
                (@"[!@#$%^&*(),.?{}|<>]", "Пароль должен содержать хотя бы один специальный символ.")
            };

            if (password.Length < MinLength)
                return new ValidationResult($"Пароль должен быть не менее {MinLength} символов.");

            foreach (var (pattern, errorMessage) in checks)
            {
                if (!Regex.IsMatch(password, pattern))
                    return new ValidationResult(errorMessage);
            }

            // TODO: - проверить, что работает без сбоев
            return ValidationResult.Success!;
        }
    }
}
