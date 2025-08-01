using System.ComponentModel.DataAnnotations;
using System.Globalization;

public class DateRangeValidation : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is string dateString &&
            DateTime.TryParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
        {
            var minDate = new DateTime(2025, 1, 1);
            var maxDate = new DateTime(2027, 12, 31);

            if (parsedDate >= minDate && parsedDate <= maxDate)
                return ValidationResult.Success;
            else
                return new ValidationResult(ErrorMessage);
        }
        return new ValidationResult("Invalid date format. Use dd/MM/yyyy.");
    }
}

