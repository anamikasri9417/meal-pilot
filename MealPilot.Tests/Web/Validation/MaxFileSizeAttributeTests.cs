using System.ComponentModel.DataAnnotations;
using MealPilot.Web.Validation;
using Microsoft.AspNetCore.Http;
using Moq;

namespace MealPilot.Tests.Web.Validation;

public class MaxFileSizeAttributeTests
{
    private static IFormFile CreateMockFile(long length)
    {
        var mock = new Mock<IFormFile>();
        mock.Setup(f => f.Length).Returns(length);
        mock.Setup(f => f.FileName).Returns("test.jpg");
        return mock.Object;
    }

    private static ValidationResult? Validate(MaxFileSizeAttribute attr, object? value)
    {
        var context = new ValidationContext(new object());
        return attr.GetValidationResult(value, context);
    }

    [Fact]
    public void IsValid_UnderLimit_ReturnsSuccess()
    {
        var attr = new MaxFileSizeAttribute(5 * 1024 * 1024);
        var file = CreateMockFile(1 * 1024 * 1024);
        Assert.Equal(ValidationResult.Success, Validate(attr, file));
    }

    [Fact]
    public void IsValid_OverLimit_ReturnsError()
    {
        var attr = new MaxFileSizeAttribute(5 * 1024 * 1024);
        var file = CreateMockFile(6 * 1024 * 1024);
        var result = Validate(attr, file);
        Assert.NotEqual(ValidationResult.Success, result);
        Assert.Contains("5 MB", result!.ErrorMessage);
    }

    [Fact]
    public void IsValid_ExactLimit_ReturnsSuccess()
    {
        long limit = 5 * 1024 * 1024;
        var attr = new MaxFileSizeAttribute(limit);
        var file = CreateMockFile(limit);
        Assert.Equal(ValidationResult.Success, Validate(attr, file));
    }

    [Fact]
    public void IsValid_NullValue_ReturnsSuccess()
    {
        var attr = new MaxFileSizeAttribute(5 * 1024 * 1024);
        Assert.Equal(ValidationResult.Success, Validate(attr, null));
    }

    [Fact]
    public void IsValid_NonFile_ReturnsSuccess()
    {
        var attr = new MaxFileSizeAttribute(5 * 1024 * 1024);
        Assert.Equal(ValidationResult.Success, Validate(attr, "not a file"));
    }
}
