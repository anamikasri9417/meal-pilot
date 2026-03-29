using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;
using MealPilot.Domain.Interfaces;
using MealPilot.Domain.Utilities;
using MealPilot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MealPilot.Infrastructure.Repositories;

public class BillRepository : BaseRepository<Bill>, IBillRepository
{
    public BillRepository(AppDbContext context) : base(context) { }

    public override async Task<Bill?> GetByIdAsync(Guid id) =>
        await DbSet
            .Include(b => b.Employee)
            .Include(b => b.ActionPerformer)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<(IReadOnlyList<Bill> Items, int TotalCount)> GetByEmployeeIdPagedAsync(
        Guid employeeId, BillStatus? statusFilter, int page, int pageSize)
    {
        var query = BuildEmployeeBillsQuery(employeeId, statusFilter);
        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return (items, total);
    }

    public async Task<(IReadOnlyList<Bill> Items, int TotalCount)> GetPendingBillsPagedAsync(
        int page, int pageSize)
    {
        var query = BuildPendingQuery();
        var total = await query.CountAsync();
        var items = await query
            .OrderBy(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return (items, total);
    }

    private IQueryable<Bill> BuildEmployeeBillsQuery(Guid employeeId, BillStatus? statusFilter)
    {
        var query = DbSet
            .Include(b => b.Employee)
            .Include(b => b.ActionPerformer)
            .Where(b => b.EmployeeId == employeeId);
        if (statusFilter.HasValue)
            query = query.Where(b => b.Status == statusFilter.Value);
        return query;
    }

    private IQueryable<Bill> BuildPendingQuery() =>
        DbSet
            .Include(b => b.Employee)
            .Include(b => b.ActionPerformer)
            .Where(b => b.Status == BillStatus.PendingApproval);

    public async Task<decimal> GetDailyTotalAsync(Guid employeeId, DateTime forDate)
    {
        var day = forDate.Date;
        // SQLite cannot translate Sum over decimal; sum in-memory (small set: one employee × one day).
        var amounts = await DbSet
            .AsNoTracking()
            .Where(b =>
                b.EmployeeId    == employeeId &&
                b.DateOfExpense == day &&
                b.Status        != BillStatus.Rejected)
            .Select(b => b.Amount)
            .ToListAsync();

        var raw = amounts.Sum();
        return Money.Round(raw);
    }

    public async Task<IReadOnlyList<Bill>> GetStalePendingBillsAsync(DateTime cutoffUtc) =>
        await DbSet
            .Where(b => b.Status == BillStatus.PendingApproval && b.CreatedAt <= cutoffUtc)
            .ToListAsync();

    public async Task UpdateRangeAsync(IEnumerable<Bill> bills)
    {
        DbSet.UpdateRange(bills);
        await Context.SaveChangesAsync();
    }
}
