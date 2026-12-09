using System.Globalization;
using System.Windows.Controls;

namespace pr8validation.ValidationRules
{
    public class MinLengthRule : ValidationRule
    {
        public int MinLength { get; set; } = 3;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input.Length > 0 && input.Length < MinLength)
            {
                return new ValidationResult(false, "Минимум " + MinLength + " символа");
            }

            return ValidationResult.ValidResult;
        }
    }
}
