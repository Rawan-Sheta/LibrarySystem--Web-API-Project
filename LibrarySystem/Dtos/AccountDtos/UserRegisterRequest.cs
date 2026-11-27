using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.AccountDtos
{
    public record UserRegisterRequest(
        [Required] string FullName,
        [Required, EmailAddress] string Email,
        [Required, MinLength(6)] string Password);
}
