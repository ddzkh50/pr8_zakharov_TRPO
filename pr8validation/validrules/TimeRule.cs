using System.Globalization;
using System.Windows.Controls;

namespace pr8validation.ValidationRules
{
    public class TimeRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input == string.Empty)
            {
                return new ValidationResult(false, "Введите продолжительность");
            }

            if (!int.TryParse(input, out int minutes))
            {
                return new ValidationResult(false, "Продолжительность должна быть целым числом");
            }

            if (minutes <= 0)
            {
                return new ValidationResult(false, "Продолжительность должна быть больше нуля");
            }

            return ValidationResult.ValidResult;
        }
    }
}
