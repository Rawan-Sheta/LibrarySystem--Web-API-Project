using System.Linq.Expressions;
using LibrarySystem.Entities;
using LibrarySystem.Results;

namespace LibrarySystem.Repositories
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        // includes => navigation properties to load, e.g. "Author" or "Loans.Book"
        Task<IEnumerable<T>> GetAllAsync(params string[] includes);
        Task<IEnumerable<T>> GetWhereAsync(Expression<Func<T, bool>> predicate, params string[] includes);
        Task<PaginatedList<T>> GetPagedAsync(int pageNumber, int pageSize, Expression<Func<T, bool>>? filter = null, params string[] includes);
        Task<T?> GetByIdAsync(int id, params string[] includes);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<T> CreateAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
    }
}
