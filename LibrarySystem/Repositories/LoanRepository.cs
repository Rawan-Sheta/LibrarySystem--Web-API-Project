using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using LibrarySystem.Data;
using LibrarySystem.Entities;

namespace LibrarySystem.Repositories
{
    public class LoanRepository(ApplicationDbContext dbContext) : ILoanRepository
    {
        public async Task<IEnumerable<Loan>> GetAllAsync(Expression<Func<Loan, bool>>? filter = null)
        {
            var query = dbContext.Loans
                                 .AsNoTracking()
                                 .Include(l => l.Book)
                                 .Include(l => l.Borrower)
                                 .AsQueryable();

            if (filter is not null)
                query = query.Where(filter);

            return await query.OrderByDescending(l => l.LoanDate).ToListAsync();
        }

        public async Task<Loan?> GetActiveLoanAsync(int bookId, int borrowerId)
            => await dbContext.Loans
                              .Include(l => l.Book)
                              .Include(l => l.Borrower)
                              .FirstOrDefaultAsync(l => l.BookId == bookId
                                                     && l.BorrowerId == borrowerId
                                                     && l.ReturnDate == null);

        public async Task<bool> AnyAsync(Expression<Func<Loan, bool>> predicate)
            => await dbContext.Loans.AnyAsync(predicate);

        public async Task<Loan> CreateAsync(Loan loan)
        {
            await dbContext.Loans.AddAsync(loan);
            await dbContext.SaveChangesAsync();
            return loan;
        }

        public async Task UpdateAsync(Loan loan)
        {
            if (dbContext.Entry(loan).State == EntityState.Detached)
                dbContext.Loans.Update(loan);

            await dbContext.SaveChangesAsync();
        }
    }
}
