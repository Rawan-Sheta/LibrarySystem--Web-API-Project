using LibrarySystem.Dtos.BorrowerDtos;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public interface IBorrowerService
    {
        Task<GenericResult<PaginatedList<GetBorrowerResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<GenericResult<GetBorrowerDetailsResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetBorrowerResponse>> CreateAsync(CreateBorrowerRequest request);
        Task<GenericResult<GetBorrowerResponse>> UpdateAsync(int id, UpdateBorrowerRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
