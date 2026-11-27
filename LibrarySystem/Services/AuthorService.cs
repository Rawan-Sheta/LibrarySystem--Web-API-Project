using AutoMapper;
using LibrarySystem.Dtos.AuthorDtos;
using LibrarySystem.Entities;
using LibrarySystem.Helper;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class AuthorService(IGenericRepository<Author> repository,
                               IGenericRepository<Book> bookRepository,
                               IMapper mapper) : IAuthorService
    {
        public async Task<GenericResult<PaginatedList<GetAuthorResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            searchTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();

            var authors = await repository.GetPagedAsync(pageNumber, pageSize,
                a => searchTerm == null || a.Name.Contains(searchTerm),
                nameof(Author.Books));

            var response = authors.Map(data => mapper.Map<IEnumerable<GetAuthorResponse>>(data));
            return GenericResult<PaginatedList<GetAuthorResponse>>.Success(response);
        }

        public async Task<GenericResult<GetAuthorDetailsResponse>> GetByIdAsync(int id)
        {
            // Author => Books => Loans (to know if each book is available)
            var author = await repository.GetByIdAsync(id, "Books.Loans");

            if (author is null)
                return GenericResult<GetAuthorDetailsResponse>.NotFound($"Author with Id = {id} is not found.");

            return GenericResult<GetAuthorDetailsResponse>.Success(mapper.Map<GetAuthorDetailsResponse>(author));
        }

        public async Task<GenericResult<GetAuthorResponse>> CreateAsync(CreateAuthorRequest request)
        {
            if (request.BirthDate >= DateHelper.Today)
                return GenericResult<GetAuthorResponse>.Failure("BirthDate must be in the past.");

            var author = mapper.Map<Author>(request);
            await repository.CreateAsync(author);

            return GenericResult<GetAuthorResponse>.Success(mapper.Map<GetAuthorResponse>(author));
        }

        public async Task<GenericResult<GetAuthorResponse>> UpdateAsync(int id, UpdateAuthorRequest request)
        {
            var author = await repository.GetByIdAsync(id, nameof(Author.Books));

            if (author is null)
                return GenericResult<GetAuthorResponse>.NotFound($"Author with Id = {id} is not found.");

            if (request.BirthDate >= DateHelper.Today)
                return GenericResult<GetAuthorResponse>.Failure("BirthDate must be in the past.");

            mapper.Map(request, author);
            await repository.UpdateAsync(author);

            return GenericResult<GetAuthorResponse>.Success(mapper.Map<GetAuthorResponse>(author));
        }

        public async Task<Result> DeleteAsync(int id)
        {
            if (!await repository.ExistsAsync(a => a.Id == id))
                return Result.NotFound($"Author with Id = {id} is not found.");

            if (await bookRepository.ExistsAsync(b => b.AuthorId == id))
                return Result.Conflict("Cannot delete an author who still has books.");

            await repository.DeleteAsync(id);
            return Result.Success();
        }
    }
}
