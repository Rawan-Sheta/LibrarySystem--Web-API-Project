using AutoMapper;
using LibrarySystem.Dtos.LoanDtos;
using LibrarySystem.Entities;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class LoanService(ILoanRepository repository,
                             IGenericRepository<Book> bookRepository,
                             IGenericRepository<Borrower> borrowerRepository,
                             IMapper mapper) : ILoanService
    {
        public async Task<GenericResult<IEnumerable<GetLoanResponse>>> GetAllAsync(int? bookId, int? borrowerId, bool activeOnly)
        {
            var loans = await repository.GetAllAsync(l =>
                   (bookId == null || l.BookId == bookId)
                && (borrowerId == null || l.BorrowerId == borrowerId)
                && (!activeOnly || l.ReturnDate == null));

            return GenericResult<IEnumerable<GetLoanResponse>>.Success(mapper.Map<IEnumerable<GetLoanResponse>>(loans));
        }

        public async Task<GenericResult<GetLoanResponse>> BorrowAsync(BorrowBookRequest request)
        {
            var book = await bookRepository.GetByIdAsync(request.BookId);
            if (book is null)
                return GenericResult<GetLoanResponse>.NotFound($"Book with Id = {request.BookId} is not found.");

            var borrower = await borrowerRepository.GetByIdAsync(request.BorrowerId);
            if (borrower is null)
                return GenericResult<GetLoanResponse>.NotFound($"Borrower with Id = {request.BorrowerId} is not found.");

            if (await repository.AnyAsync(l => l.BookId == request.BookId && l.ReturnDate == null))
                return GenericResult<GetLoanResponse>.Conflict($"Book '{book.Title}' is currently on loan.");

            var loan = new Loan
            {
                BookId = book.Id,
                Book = book,
                BorrowerId = borrower.Id,
                Borrower = borrower,
                LoanDate = DateTime.Now
            };

            await repository.CreateAsync(loan);

            return GenericResult<GetLoanResponse>.Success(mapper.Map<GetLoanResponse>(loan));
        }

        public async Task<GenericResult<GetLoanResponse>> ReturnAsync(ReturnBookRequest request)
        {
            var loan = await repository.GetActiveLoanAsync(request.BookId, request.BorrowerId);

            if (loan is null)
                return GenericResult<GetLoanResponse>.NotFound(
                    $"No active loan found for Book Id = {request.BookId} and Borrower Id = {request.BorrowerId}.");

            loan.ReturnDate = DateTime.Now;
            await repository.UpdateAsync(loan);

            return GenericResult<GetLoanResponse>.Success(mapper.Map<GetLoanResponse>(loan));
        }
    }
}
