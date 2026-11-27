using AutoMapper;
using LibrarySystem.Dtos.BorrowerDtos;
using LibrarySystem.Entities;
using LibrarySystem.Helper;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class BorrowerService(IGenericRepository<Borrower> repository,
                                 ILoanRepository loanRepository,
                                 IMapper mapper) : IBorrowerService
    {
        public async Task<GenericResult<PaginatedList<GetBorrowerResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            searchTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();

            var borrowers = await repository.GetPagedAsync(pageNumber, pageSize,
                b => searchTerm == null || b.Name.Contains(searchTerm),
                nameof(Borrower.Loans));

            var response = borrowers.Map(data => mapper.Map<IEnumerable<GetBorrowerResponse>>(data));
            return GenericResult<PaginatedList<GetBorrowerResponse>>.Success(response);
        }

        public async Task<GenericResult<GetBorrowerDetailsResponse>> GetByIdAsync(int id)
        {
            // Borrower => Loans => Book
            var borrower = await repository.GetByIdAsync(id, "Loans.Book");

            if (borrower is null)
                return GenericResult<GetBorrowerDetailsResponse>.NotFound($"Borrower with Id = {id} is not found.");

            return GenericResult<GetBorrowerDetailsResponse>.Success(mapper.Map<GetBorrowerDetailsResponse>(borrower));
        }

        public async Task<GenericResult<GetBorrowerResponse>> CreateAsync(CreateBorrowerRequest request)
        {
            var membershipDate = request.MembershipDate ?? DateHelper.Today;

            if (membershipDate > DateHelper.Today)
                return GenericResult<GetBorrowerResponse>.Failure("MembershipDate cannot be in the future.");

            var borrower = new Borrower
            {
                Name = request.Name,
                MembershipDate = membershipDate
            };

            await repository.CreateAsync(borrower);

            return GenericResult<GetBorrowerResponse>.Success(mapper.Map<GetBorrowerResponse>(borrower));
        }

        public async Task<GenericResult<GetBorrowerResponse>> UpdateAsync(int id, UpdateBorrowerRequest request)
        {
            var borrower = await repository.GetByIdAsync(id, nameof(Borrower.Loans));

            if (borrower is null)
                return GenericResult<GetBorrowerResponse>.NotFound($"Borrower with Id = {id} is not found.");

            if (request.MembershipDate > DateHelper.Today)
                return GenericResult<GetBorrowerResponse>.Failure("MembershipDate cannot be in the future.");

            mapper.Map(request, borrower);
            await repository.UpdateAsync(borrower);

            return GenericResult<GetBorrowerResponse>.Success(mapper.Map<GetBorrowerResponse>(borrower));
        }

        public async Task<Result> DeleteAsync(int id)
        {
            if (!await repository.ExistsAsync(b => b.Id == id))
                return Result.NotFound($"Borrower with Id = {id} is not found.");

            if (await loanRepository.AnyAsync(l => l.BorrowerId == id && l.ReturnDate == null))
                return Result.Conflict("Cannot delete a borrower who still has books on loan.");

            await repository.DeleteAsync(id);
            return Result.Success();
        }
    }
}
