using System.Linq.Expressions;
using LibrarySystem.Entities;

namespace LibrarySystem.Repositories
{
    // Loan has a composite key (not a BaseEntity) so it has its own repository
    public interface ILoanRepository
    {
        Task<IEnumerable<Loan>> GetAllAsync(Expression<Func<Loan, bool>>? filter = null);
        Task<Loan?> GetActiveLoanAsync(int bookId, int borrowerId);
        Task<bool> AnyAsync(Expression<Func<Loan, bool>> predicate);
        Task<Loan> CreateAsync(Loan loan);
        Task UpdateAsync(Loan loan);
    }
}
