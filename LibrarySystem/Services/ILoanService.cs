using LibrarySystem.Dtos.LoanDtos;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public interface ILoanService
    {
        Task<GenericResult<IEnumerable<GetLoanResponse>>> GetAllAsync(int? bookId, int? borrowerId, bool activeOnly);
        Task<GenericResult<GetLoanResponse>> BorrowAsync(BorrowBookRequest request);
        Task<GenericResult<GetLoanResponse>> ReturnAsync(ReturnBookRequest request);
    }
}
