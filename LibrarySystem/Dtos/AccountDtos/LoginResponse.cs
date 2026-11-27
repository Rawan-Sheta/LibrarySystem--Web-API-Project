namespace LibrarySystem.Dtos.AccountDtos
{
    public record LoginResponse(string Token, DateTime ExpiresAt, string Email, string FullName);
}
