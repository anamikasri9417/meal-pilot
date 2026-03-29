using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;

namespace MealPilot.Domain.Interfaces;

public interface IBillRepository : IRepository<Bill>
{
    Task<(IReadOnlyList<Bill> Items, int TotalCount)> GetByEmployeeIdPagedAsync(
        Guid employeeId, BillStatus? statusFilter, int page, int pageSize);
    Task<(IReadOnlyList<Bill> Items, int TotalCount)> GetPendingBillsPagedAsync(int page, int pageSize);
    Task<decimal> GetDailyTotalAsync(Guid employeeId, DateTime forDate);
    Task<IReadOnlyList<Bill>> GetStalePendingBillsAsync(DateTime cutoffUtc);
    Task UpdateRangeAsync(IEnumerable<Bill> bills);
}
