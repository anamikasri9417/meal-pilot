using MealPilot.Domain.Entities;

namespace MealPilot.Tests.Domain.Entities;

public class UserRoleTests
{
    [Fact]
    public void Create_ValidInput_CreatesRole()
    {
        var userId = Guid.NewGuid();
        var role = UserRole.Create(userId, "Employee");

        Assert.Equal(userId, role.UserId);
        Assert.Equal("Employee", role.Role);
    }

    [Fact]
    public void Create_TrimsRole()
    {
        var role = UserRole.Create(Guid.NewGuid(), "  Manager  ");
        Assert.Equal("Manager", role.Role);
    }

    [Fact]
    public void Create_EmptyUserId_Throws()
    {
        Assert.Throws<ArgumentException>(() => UserRole.Create(Guid.Empty, "Employee"));
    }

    [Fact]
    public void Create_EmptyRole_Throws()
    {
        Assert.Throws<ArgumentException>(() => UserRole.Create(Guid.NewGuid(), ""));
    }

    [Fact]
    public void Create_WhitespaceRole_Throws()
    {
        Assert.Throws<ArgumentException>(() => UserRole.Create(Guid.NewGuid(), "   "));
    }
}
