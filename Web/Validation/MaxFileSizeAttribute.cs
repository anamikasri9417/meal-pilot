using System.ComponentModel.DataAnnotations;

namespace MealPilot.Web.Validation;

[AttributeUsage(AttributeTargets.Property)]
public class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly long _maxBytes;

    public MaxFileSizeAttribute(long maxBytes)
    {
        _maxBytes = maxBytes;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file)
            return ValidationResult.Success;

        if (file.Length > _maxBytes)
        {
            var maxMb = _maxBytes / (1024.0 * 1024.0);
            return new ValidationResult($"Receipt file must not exceed {maxMb:F0} MB.");
        }

        return ValidationResult.Success;
    }
}
