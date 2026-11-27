using LibrarySystem.Dtos.AuthorDtos;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public interface IAuthorService
    {
        Task<GenericResult<PaginatedList<GetAuthorResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<GenericResult<GetAuthorDetailsResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetAuthorResponse>> CreateAsync(CreateAuthorRequest request);
        Task<GenericResult<GetAuthorResponse>> UpdateAsync(int id, UpdateAuthorRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
