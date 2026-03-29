using MealPilot.Domain.Entities;

namespace MealPilot.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByIdWithRolesAsync(Guid id);
    Task<IReadOnlyList<User>> GetAllWithRolesAsync();
    Task<User?> GetByEmployeeCodeWithRolesAsync(string employeeCode);
}
