using CoreApp.Entities;
using CoreApp.Exceptions;
using CoreApp.Repositories;

namespace Infrastructure.Repositories;

public class MemoryGenericRepository<T>: IGenericRepositoryAsync<T> 
    where T: EntityBase
{
    protected Dictionary<Guid, T> _data = new();
    
    public Task<T?> FindByIdAsync(Guid id)
    {
        var result = _data.TryGetValue(id, out var value) ? value : null;
        return Task.FromResult(result);    
    }

    public Task<IEnumerable<T>> FindAllAsync()
    {
        var result = _data.Values;
        return Task.FromResult(result.AsEnumerable());
    }

    public Task<PagedResult<T>> FindPagedAsync(int page, int pageSize)
    {
        var totalCount = _data.Values.Count;
        var items = _data.Values
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        var result = new PagedResult<T>(items, totalCount, page, pageSize);
        return Task.FromResult(result);
    }

    public Task<T> AddAsync(T entity)
    {
        _data.Add(entity.Id, entity);
        return Task.FromResult(entity);
    }

    public Task<T> UpdateAsync(T entity)
    {
        if (!_data.ContainsKey(entity.Id))
        {
            throw new EntityNotFoundException($"Entity with ID {entity.Id} not found.");
        }

        _data[entity.Id] = entity;
        return Task.FromResult(entity);
    }

    public Task RemoveByIdAsync(Guid id)
    {
        if (!_data.ContainsKey(id))
        {
            throw new EntityNotFoundException($"Entity with ID {id} not found.");
        }
        _data.Remove(id);
        return Task.CompletedTask;
    }
}
