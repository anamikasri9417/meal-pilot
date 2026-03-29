namespace MealPilot.Domain.Entities;

public class UserRole
{
    public Guid   UserId { get; private set; }
    public string Role   { get; private set; } = string.Empty;

    public User User { get; private set; } = null!;

    private UserRole() { }

    public static UserRole Create(Guid userId, string role)
    {
        if (userId == Guid.Empty)          throw new ArgumentException("UserId required.");
        if (string.IsNullOrWhiteSpace(role)) throw new ArgumentException("Role required.");

        return new UserRole { UserId = userId, Role = role.Trim() };
    }
}
