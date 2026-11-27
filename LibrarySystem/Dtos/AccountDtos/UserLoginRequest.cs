using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.AccountDtos
{
    public record UserLoginRequest(
        [Required, EmailAddress] string Email,
        [Required] string Password);
}
