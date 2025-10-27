using E_Learning_Platform_API.Entities;

// Repositories/IRepository.cs
namespace E_Learning_Platform_API.Repositories;
public interface IRepository<T> where T : class, IEntity
{
    Task<T> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}




















