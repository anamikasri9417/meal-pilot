using MealPilot.Domain.Entities;
using MealPilot.Domain.Interfaces;
using MealPilot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MealPilot.Infrastructure.Repositories;

public abstract class BaseRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> DbSet;

    protected BaseRepository(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id) =>
        await DbSet.FindAsync(id);

    public virtual async Task AddAsync(T entity)
    {
        DbSet.Add(entity);
        await Context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(T entity)
    {
        await Context.SaveChangesAsync();
    }
}
