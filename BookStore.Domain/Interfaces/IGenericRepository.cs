using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace BookStore.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : MainBaseEntity
    {
        // Raw queryable for advanced queries (filtering, projection, paging)
        IQueryable<T> Query(bool includeDeleted = false);

        Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
            bool asNoTracking = false);

        Task<IEnumerable<T>> GetAllWithDeletedAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
            bool asNoTracking = false);

        Task<T?> GetAsync(
            Expression<Func<T, bool>> predicate,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
            bool asNoTracking = false);

        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        Task CreateAsync(T entity);
        void Update(T entity);
        Task SoftDeleteAsync(int id, string? deletedBy = null);
        Task HardDeleteAsync(int id);
        Task RestoreAsync(int id);
    }
}
