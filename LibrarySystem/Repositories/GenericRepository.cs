using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Results;

namespace LibrarySystem.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _dbContext;

        public GenericRepository(ApplicationDbContext dbContext)
            => _dbContext = dbContext;

        public async Task<IEnumerable<T>> GetAllAsync(params string[] includes)
            => await ApplyIncludes(_dbContext.Set<T>().AsNoTracking(), includes)
                        .OrderBy(e => e.Id)
                        .ToListAsync();

        public async Task<IEnumerable<T>> GetWhereAsync(Expression<Func<T, bool>> predicate, params string[] includes)
            => await ApplyIncludes(_dbContext.Set<T>().Where(predicate), includes)
                        .OrderBy(e => e.Id)
                        .ToListAsync();

        public async Task<PaginatedList<T>> GetPagedAsync(int pageNumber, int pageSize, Expression<Func<T, bool>>? filter = null, params string[] includes)
        {
            // PaginatedList validates PageNumber (>= 1) and PageSize (1..20)
            var paginatedList = new PaginatedList<T> { PageNumber = pageNumber, PageSize = pageSize };

            var query = _dbContext.Set<T>().AsNoTracking();

            if (filter is not null)
                query = query.Where(filter);

            var totalCount = await query.CountAsync();

            var data = await ApplyIncludes(query, includes)
                                .OrderBy(e => e.Id)
                                .Skip((paginatedList.PageNumber - 1) * paginatedList.PageSize)
                                .Take(paginatedList.PageSize)
                                .ToListAsync();

            paginatedList.TotalRecords = totalCount;
            paginatedList.TotalPages = (int)Math.Ceiling(totalCount / (double)paginatedList.PageSize);
            paginatedList.Data = data;

            return paginatedList;
        }

        // Tracked query => the returned entity can be modified then saved with UpdateAsync
        public async Task<T?> GetByIdAsync(int id, params string[] includes)
            => await ApplyIncludes(_dbContext.Set<T>(), includes)
                        .FirstOrDefaultAsync(e => e.Id == id);

        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
            => await _dbContext.Set<T>().AnyAsync(predicate);

        public async Task<T> CreateAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            // If the entity came from GetByIdAsync it is already tracked; just save the changes.
            if (_dbContext.Entry(entity).State == EntityState.Detached)
                _dbContext.Set<T>().Update(entity);

            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _dbContext.Set<T>().FindAsync(id);

            if (entity is null)
                return false;

            // SoftDeleteInterceptor converts this into IsDeleted = true
            _dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        private static IQueryable<T> ApplyIncludes(IQueryable<T> query, string[] includes)
        {
            foreach (var include in includes)
                query = query.Include(include);

            return query;
        }
    }
}
