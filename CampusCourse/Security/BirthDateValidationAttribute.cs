using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Security
{
    public class BirthDateValidationAttribute : ValidationAttribute
    {
        private const int MinAge = 16;

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is not DateTime birthDate)
                return new ValidationResult("Invalid birth date format.");

            if (birthDate > DateTime.Now)
                return new ValidationResult("Birth date cannot be in the future.");

            var age = DateTime.Now.Year - birthDate.Year;
            if (birthDate > DateTime.Now.AddYears(-age)) age--;

            if (age < MinAge)
                return new ValidationResult($"User must be at least {MinAge} years old.");

            return ValidationResult.Success;
        }
    }
}
