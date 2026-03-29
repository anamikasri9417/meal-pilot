using MealPilot.Domain.Entities;

namespace MealPilot.Tests.Domain.Entities;

public class UserTests
{
    [Fact]
    public void Create_ValidInput_CreatesUser()
    {
        var user = User.Create("emp001", "Anamika Srivastava");

        Assert.Equal("EMP001", user.EmployeeCode);
        Assert.Equal("Anamika Srivastava", user.Name);
        Assert.NotEqual(Guid.Empty, user.Id);
    }

    [Fact]
    public void Create_UppercasesEmployeeCode()
    {
        var user = User.Create("emp002", "Rahul");
        Assert.Equal("EMP002", user.EmployeeCode);
    }

    [Fact]
    public void Create_SanitizesName()
    {
        var user = User.Create("EMP003", "<b>Priya</b>");
        Assert.Equal("Priya", user.Name);
    }

    [Fact]
    public void Create_SanitizesEmployeeCode()
    {
        var user = User.Create("<script>x</script>EMP004", "Test");
        Assert.Equal("XEMP004", user.EmployeeCode);
    }

    [Fact]
    public void Create_EmptyEmployeeCode_Throws()
    {
        Assert.Throws<ArgumentException>(() => User.Create("", "Name"));
    }

    [Fact]
    public void Create_EmptyName_Throws()
    {
        Assert.Throws<ArgumentException>(() => User.Create("EMP001", ""));
    }

    [Fact]
    public void HasRole_ExistingRole_ReturnsTrue()
    {
        var user = User.Create("EMP001", "Test User");
        var role = UserRole.Create(user.Id, "Employee");
        user.Roles.Add(role);

        Assert.True(user.HasRole("Employee"));
    }

    [Fact]
    public void HasRole_MissingRole_ReturnsFalse()
    {
        var user = User.Create("EMP001", "Test User");
        Assert.False(user.HasRole("Manager"));
    }
}
