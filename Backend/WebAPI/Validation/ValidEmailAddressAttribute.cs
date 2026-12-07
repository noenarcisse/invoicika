using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace WebAPI.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class ValidEmailAddressAttribute : ValidationAttribute
    {
        private static readonly Regex EmailRegex = new(
            @"^(?=.{1,254}$)(?=.{1,64}@)" +
            @"[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*" +
            @"@" +
            @"[\p{L}\p{N}](?:[\p{L}\p{N}-]{0,61}[\p{L}\p{N}])?" +
            @"(?:\.[\p{L}\p{N}](?:[\p{L}\p{N}-]{0,61}[\p{L}\p{N}])?)+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public ValidEmailAddressAttribute()
        {
            ErrorMessage = "The {0} field is not a valid email address.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string email && EmailRegex.IsMatch(email))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }
    }
}
