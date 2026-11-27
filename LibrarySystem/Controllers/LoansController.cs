using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Dtos.LoanDtos;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    [Route("api/[controller]")] // /api/Loans
    [Tags("Loans")]
    public class LoansController(ILoanService service) : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(int? bookId = null, int? borrowerId = null, bool activeOnly = false)
            => HandleResult(await service.GetAllAsync(bookId, borrowerId, activeOnly));

        [HttpPost("borrow")]
        [Authorize]
        public async Task<IActionResult> Borrow(BorrowBookRequest request)
            => HandleCreatedResult(await service.BorrowAsync(request));

        [HttpPut("return")]
        [Authorize]
        public async Task<IActionResult> Return(ReturnBookRequest request)
            => HandleResult(await service.ReturnAsync(request));
    }
}
