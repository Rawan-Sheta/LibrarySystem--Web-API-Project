using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Dtos.BookDtos;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    [Route("api/[controller]")] // /api/Books
    [Tags("Books")]
    public class BooksController(IBookService service) : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, int? authorId = null)
            => HandleResult(await service.GetAllAsync(pageNumber, pageSize, searchTerm, authorId));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => HandleResult(await service.GetByIdAsync(id));

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(CreateBookRequest request)
            => HandleCreatedResult(await service.CreateAsync(request));

        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, UpdateBookRequest request)
            => HandleResult(await service.UpdateAsync(id, request));

        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
            => HandleResult(await service.DeleteAsync(id));
    }
}
