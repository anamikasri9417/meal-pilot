using System.ComponentModel.DataAnnotations;
using MealPilot.Web.Validation;
using Microsoft.AspNetCore.Http;
using Moq;

namespace MealPilot.Tests.Web.Validation;

public class AllowedFileTypesAttributeTests
{
    private static IFormFile CreateMockFile(string fileName)
    {
        var mock = new Mock<IFormFile>();
        mock.Setup(f => f.FileName).Returns(fileName);
        mock.Setup(f => f.Length).Returns(1024);
        return mock.Object;
    }

    private static ValidationResult? Validate(AllowedFileTypesAttribute attr, object? value)
    {
        var context = new ValidationContext(new object());
        return attr.GetValidationResult(value, context);
    }

    [Fact]
    public void IsValid_AllowedExtension_ReturnsSuccess()
    {
        var attr = new AllowedFileTypesAttribute(".jpg", ".png", ".pdf");
        var file = CreateMockFile("receipt.jpg");
        Assert.Equal(ValidationResult.Success, Validate(attr, file));
    }

    [Fact]
    public void IsValid_AllowedExtension_CaseInsensitive()
    {
        var attr = new AllowedFileTypesAttribute(".jpg", ".png");
        var file = CreateMockFile("receipt.JPG");
        Assert.Equal(ValidationResult.Success, Validate(attr, file));
    }

    [Fact]
    public void IsValid_DisallowedExtension_ReturnsError()
    {
        var attr = new AllowedFileTypesAttribute(".jpg", ".png");
        var file = CreateMockFile("virus.exe");
        var result = Validate(attr, file);
        Assert.NotEqual(ValidationResult.Success, result);
        Assert.Contains(".jpg", result!.ErrorMessage);
    }

    [Fact]
    public void IsValid_NullValue_ReturnsSuccess()
    {
        var attr = new AllowedFileTypesAttribute(".jpg");
        Assert.Equal(ValidationResult.Success, Validate(attr, null));
    }

    [Fact]
    public void IsValid_NonFile_ReturnsSuccess()
    {
        var attr = new AllowedFileTypesAttribute(".jpg");
        Assert.Equal(ValidationResult.Success, Validate(attr, "not a file"));
    }

    [Fact]
    public void IsValid_PdfExtension_Allowed()
    {
        var attr = new AllowedFileTypesAttribute(".jpg", ".pdf");
        var file = CreateMockFile("document.pdf");
        Assert.Equal(ValidationResult.Success, Validate(attr, file));
    }
}
