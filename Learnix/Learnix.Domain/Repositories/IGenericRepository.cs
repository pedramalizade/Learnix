using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Repositories
{
    public interface IGenericRepository<T> where T: class
    {
        Task<T> GetAsync(BaseId id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task RemoveAsync(T entity);
    }
}
