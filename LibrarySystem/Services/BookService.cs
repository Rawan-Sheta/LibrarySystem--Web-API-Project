using AutoMapper;
using LibrarySystem.Dtos.BookDtos;
using LibrarySystem.Entities;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class BookService(IGenericRepository<Book> repository,
                             IGenericRepository<Author> authorRepository,
                             ILoanRepository loanRepository,
                             IMapper mapper) : IBookService
    {
        private static readonly string[] BookIncludes = { nameof(Book.Author), nameof(Book.Loans) };

        public async Task<GenericResult<PaginatedList<GetBookResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, int? authorId)
        {
            searchTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();

            var books = await repository.GetPagedAsync(pageNumber, pageSize,
                b => (searchTerm == null || b.Title.Contains(searchTerm) || b.ISBN.Contains(searchTerm))
                  && (authorId == null || b.AuthorId == authorId),
                BookIncludes);

            var response = books.Map(data => mapper.Map<IEnumerable<GetBookResponse>>(data));
            return GenericResult<PaginatedList<GetBookResponse>>.Success(response);
        }

        public async Task<GenericResult<GetBookResponse>> GetByIdAsync(int id)
        {
            var book = await repository.GetByIdAsync(id, BookIncludes);

            if (book is null)
                return GenericResult<GetBookResponse>.NotFound($"Book with Id = {id} is not found.");

            return GenericResult<GetBookResponse>.Success(mapper.Map<GetBookResponse>(book));
        }

        public async Task<GenericResult<GetBookResponse>> CreateAsync(CreateBookRequest request)
        {
            if (!await authorRepository.ExistsAsync(a => a.Id == request.AuthorId))
                return GenericResult<GetBookResponse>.Failure($"Author with Id = {request.AuthorId} is not found.");

            if (await repository.ExistsAsync(b => b.ISBN == request.ISBN))
                return GenericResult<GetBookResponse>.Conflict($"A book with ISBN '{request.ISBN}' already exists.");

            var book = mapper.Map<Book>(request);
            await repository.CreateAsync(book);

            return await GetByIdAsync(book.Id);
        }

        public async Task<GenericResult<GetBookResponse>> UpdateAsync(int id, UpdateBookRequest request)
        {
            var book = await repository.GetByIdAsync(id);

            if (book is null)
                return GenericResult<GetBookResponse>.NotFound($"Book with Id = {id} is not found.");

            if (!await authorRepository.ExistsAsync(a => a.Id == request.AuthorId))
                return GenericResult<GetBookResponse>.Failure($"Author with Id = {request.AuthorId} is not found.");

            if (await repository.ExistsAsync(b => b.ISBN == request.ISBN && b.Id != id))
                return GenericResult<GetBookResponse>.Conflict($"A book with ISBN '{request.ISBN}' already exists.");

            mapper.Map(request, book);
            await repository.UpdateAsync(book);

            return await GetByIdAsync(id);
        }

        public async Task<Result> DeleteAsync(int id)
        {
            if (!await repository.ExistsAsync(b => b.Id == id))
                return Result.NotFound($"Book with Id = {id} is not found.");

            if (await loanRepository.AnyAsync(l => l.BookId == id && l.ReturnDate == null))
                return Result.Conflict("Cannot delete a book that is currently on loan.");

            await repository.DeleteAsync(id);
            return Result.Success();
        }
    }
}
