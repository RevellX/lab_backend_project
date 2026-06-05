using CoreApp.Entities;
using CoreApp.Exceptions;
using CoreApp.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfGenericRepository<T>(DeaneryDbContext context) : IGenericRepositoryAsync<T>
    where T : EntityBase
{
    protected readonly DeaneryDbContext Context = context;

    protected virtual IQueryable<T> Query => Context.Set<T>();

    public async Task<T?> FindByIdAsync(Guid id)
    {
        return await Query.FirstOrDefaultAsync(entity => entity.Id == id);
    }

    public async Task<IEnumerable<T>> FindAllAsync()
    {
        return await Query.ToListAsync();
    }

    public async Task<PagedResult<T>> FindPagedAsync(int page, int pageSize)
    {
        var totalCount = await Query.CountAsync();
        var items = await Query
            .OrderBy(entity => entity.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<T>(items, totalCount, page, pageSize);
    }

    public async Task<T> AddAsync(T entity)
    {
        await Context.Set<T>().AddAsync(entity);
        return entity;
    }

    public Task<T> UpdateAsync(T entity)
    {
        if (Context.Entry(entity).State == EntityState.Detached)
        {
            Context.Set<T>().Update(entity);
        }

        return Task.FromResult(entity);
    }

    public async Task RemoveByIdAsync(Guid id)
    {
        var entity = await Context.Set<T>().FindAsync(id);
        if (entity is null)
        {
            throw new EntityNotFoundException($"Entity with ID {id} not found.");
        }

        Context.Set<T>().Remove(entity);
    }
}
