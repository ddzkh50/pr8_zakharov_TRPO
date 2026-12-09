using System;
using System.Globalization;
using System.Windows.Controls;

namespace pr8validation.ValidationRules
{
    public class DateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "Дата тренировки обязательна");
            }

            if (value is DateTime date && date.Date > DateTime.Today)
            {
                return new ValidationResult(false, "Дата тренировки не может быть из будущего");
            }

            return ValidationResult.ValidResult;
        }
    }
}
