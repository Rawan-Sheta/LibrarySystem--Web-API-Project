using LibrarySystem.Dtos.BookDtos;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public interface IBookService
    {
        Task<GenericResult<PaginatedList<GetBookResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, int? authorId);
        Task<GenericResult<GetBookResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetBookResponse>> CreateAsync(CreateBookRequest request);
        Task<GenericResult<GetBookResponse>> UpdateAsync(int id, UpdateBookRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
