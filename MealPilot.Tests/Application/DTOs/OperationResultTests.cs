using MealPilot.Application.DTOs;

namespace MealPilot.Tests.Application.DTOs;

public class OperationResultTests
{
    [Fact]
    public void Ok_SetsSuccessTrue()
    {
        var result = OperationResult<string>.Ok("data", "All good");

        Assert.True(result.Success);
        Assert.Equal("data", result.Data);
        Assert.Equal("All good", result.Message);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Fail_SetsSuccessFalse()
    {
        var result = OperationResult<string>.Fail("Something broke");

        Assert.False(result.Success);
        Assert.Null(result.Data);
        Assert.Equal("Something broke", result.Message);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Fail_WithErrors_SetsErrors()
    {
        var errors = new List<string> { "Error 1", "Error 2" }.AsReadOnly();
        var result = OperationResult<int>.Fail("Validation failed", errors);

        Assert.False(result.Success);
        Assert.Equal("Validation failed", result.Message);
        Assert.Equal(2, result.Errors.Count);
        Assert.Equal("Error 1", result.Errors[0]);
        Assert.Equal("Error 2", result.Errors[1]);
    }
}
