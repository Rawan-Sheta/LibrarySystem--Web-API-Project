using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Dtos.AccountDtos;
using LibrarySystem.Entities;
using LibrarySystem.Results;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    [Route("api/[controller]")] // /api/Account
    [Tags("Account (Register / Login)")]
    public class AccountController : BaseApiController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtService _jwtService;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IJwtService jwtService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterRequest request)
        {
            var user = new ApplicationUser
            {
                FullName = request.FullName,
                UserName = request.Email,
                Email = request.Email
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return BadRequest(Result.Failure(string.Join(" ", result.Errors.Select(e => e.Description))));

            return StatusCode(StatusCodes.Status201Created, Result.Success());
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
                return Unauthorized(Result.Failure("Invalid email or password."));

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

            if (!result.Succeeded)
                return Unauthorized(Result.Failure("Invalid email or password."));

            var response = _jwtService.GenerateToken(user);

            return Ok(GenericResult<LoginResponse>.Success(response));
        }
    }
}
