using System.ComponentModel.DataAnnotations;
using System.Globalization;

public class CustomDateFormatAttribute : ValidationAttribute
{
    private readonly string _dateFormat;

    public CustomDateFormatAttribute(string dateFormat)
    {
        _dateFormat = dateFormat;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            return ValidationResult.Success;

        if (DateTime.TryParseExact(value.ToString(),
                                   _dateFormat,
                                   CultureInfo.InvariantCulture,
                                   DateTimeStyles.None,
                                   out _))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage ?? $"Use date format: {_dateFormat}");
    }
}

