using System.ComponentModel.DataAnnotations;

namespace WebAPI.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class MaxDecimalPlacesAttribute : ValidationAttribute
    {
        private readonly int _maxDecimalPlaces;

        public MaxDecimalPlacesAttribute(int maxDecimalPlaces)
        {
            _maxDecimalPlaces = maxDecimalPlaces;
            ErrorMessage = "The {0} field cannot have more than {1} decimal places.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            if (value is not decimal number || number == decimal.Round(number, _maxDecimalPlaces))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(string.Format(ErrorMessage!, validationContext.DisplayName, _maxDecimalPlaces));
        }
    }
}
