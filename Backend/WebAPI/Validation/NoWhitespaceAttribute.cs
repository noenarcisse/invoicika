using System.ComponentModel.DataAnnotations;

namespace WebAPI.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class NoWhitespaceAttribute : ValidationAttribute
    {
        public NoWhitespaceAttribute()
        {
            ErrorMessage = "The {0} field cannot be empty or contain only whitespace.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string text || !string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }
    }
}
