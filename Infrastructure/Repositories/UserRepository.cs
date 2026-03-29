using MealPilot.Domain.Entities;
using MealPilot.Domain.Interfaces;
using MealPilot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MealPilot.Infrastructure.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByIdWithRolesAsync(Guid id) =>
        await DbSet
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<IReadOnlyList<User>> GetAllWithRolesAsync() =>
        await DbSet
            .Include(u => u.Roles)
            .OrderBy(u => u.Name)
            .ToListAsync();

    public async Task<User?> GetByEmployeeCodeWithRolesAsync(string employeeCode)
    {
        var normalized = employeeCode.Trim().ToUpperInvariant();
        return await DbSet
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.EmployeeCode == normalized);
    }
}
