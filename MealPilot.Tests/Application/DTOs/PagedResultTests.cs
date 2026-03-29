using MealPilot.Application.DTOs;

namespace MealPilot.Tests.Application.DTOs;

public class PagedResultTests
{
    [Fact]
    public void TotalPages_CalculatesCorrectly()
    {
        var result = new PagedResult<string>(new List<string>(), 50, 1, 25);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public void TotalPages_PartialPage_RoundsUp()
    {
        var result = new PagedResult<string>(new List<string>(), 26, 1, 25);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public void HasPrevious_FirstPage_ReturnsFalse()
    {
        var result = new PagedResult<string>(new List<string>(), 50, 1, 25);
        Assert.False(result.HasPrevious);
    }

    [Fact]
    public void HasPrevious_SecondPage_ReturnsTrue()
    {
        var result = new PagedResult<string>(new List<string>(), 50, 2, 25);
        Assert.True(result.HasPrevious);
    }

    [Fact]
    public void HasNext_LastPage_ReturnsFalse()
    {
        var result = new PagedResult<string>(new List<string>(), 50, 2, 25);
        Assert.False(result.HasNext);
    }

    [Fact]
    public void HasNext_FirstOfTwo_ReturnsTrue()
    {
        var result = new PagedResult<string>(new List<string>(), 50, 1, 25);
        Assert.True(result.HasNext);
    }

    [Fact]
    public void EmptyResult_ZeroTotalPages()
    {
        var result = new PagedResult<string>(new List<string>(), 0, 1, 25);
        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasPrevious);
        Assert.False(result.HasNext);
    }
}
