using CoreApp.Entities;

namespace CoreApp.Repositories;

public interface IGenericRepositoryAsync<T> where T : EntityBase
{
    Task<T?> FindByIdAsync(Guid id);
    Task<IEnumerable<T>> FindAllAsync();
    Task<PagedResult<T>> FindPagedAsync(int page, int pageSize);
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task RemoveByIdAsync(Guid id);
}

//Możesz alternatywnie zdefiniować interfejs z dwoma parametrami generycznymi: T i TKey, który jest typem pola tożsamościowego:
// public interface IGenericRepositoryAsync<T, in TKey>
//     where T: class
//     where TKey: notnull, IComparable<TKey>, IEquatable<TKey>
// {
//     Task<T?> FindByIdAsync(TKey id);
//     Task<IEnumerable<T>> FindAllAsync();
//     Task<PagedResult<T>> FindPagedAsync(int page, int pageSize);
//     Task RemoveByIdAsync(TKey id);
//     Task<T> AddAsync(T entity);
//     Task<T> UpdateAsync(TKey id, T o);
// }