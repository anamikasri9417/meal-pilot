using MealPilot.Domain.Utilities;

namespace MealPilot.Domain.Entities;

public class User : BaseEntity
{
    public string Name         { get; private set; } = string.Empty;
    public string EmployeeCode { get; private set; } = string.Empty;

    public ICollection<UserRole> Roles { get; private set; } = new List<UserRole>();
    public ICollection<Bill>     Bills { get; private set; } = new List<Bill>();

    private User() { }

    public static User Create(string employeeCode, string name)
    {
        if (string.IsNullOrWhiteSpace(employeeCode)) throw new ArgumentException("Employee code required.");
        if (string.IsNullOrWhiteSpace(name))          throw new ArgumentException("Name required.");

        return new User
        {
            EmployeeCode = InputSanitizer.Sanitize(employeeCode).ToUpper(),
            Name         = InputSanitizer.Sanitize(name)
        };
    }

    public bool HasRole(string role) => Roles.Any(r => r.Role == role);
}
