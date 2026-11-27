using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Dtos.BorrowerDtos;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    [Route("api/[controller]")] // /api/Borrowers
    [Tags("Borrowers")]
    public class BorrowersController(IBorrowerService service) : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
            => HandleResult(await service.GetAllAsync(pageNumber, pageSize, searchTerm));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => HandleResult(await service.GetByIdAsync(id));

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(CreateBorrowerRequest request)
            => HandleCreatedResult(await service.CreateAsync(request));

        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, UpdateBorrowerRequest request)
            => HandleResult(await service.UpdateAsync(id, request));

        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
            => HandleResult(await service.DeleteAsync(id));
    }
}
