using System.ComponentModel.DataAnnotations;

namespace MealPilot.Web.Validation;

[AttributeUsage(AttributeTargets.Property)]
public class AllowedFileTypesAttribute : ValidationAttribute
{
    private readonly string[] _allowedExtensions;

    public AllowedFileTypesAttribute(params string[] allowedExtensions)
    {
        _allowedExtensions = allowedExtensions
            .Select(e => e.ToLowerInvariant())
            .ToArray();
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file)
            return ValidationResult.Success;

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!_allowedExtensions.Contains(extension))
        {
            var allowed = string.Join(", ", _allowedExtensions);
            return new ValidationResult($"Only {allowed} files are allowed as proof.");
        }

        return ValidationResult.Success;
    }
}
