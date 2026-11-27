using LibrarySystem.Dtos.AccountDtos;
using LibrarySystem.Entities;

namespace LibrarySystem.Services
{
    public interface IJwtService
    {
        LoginResponse GenerateToken(ApplicationUser user);
    }
}
