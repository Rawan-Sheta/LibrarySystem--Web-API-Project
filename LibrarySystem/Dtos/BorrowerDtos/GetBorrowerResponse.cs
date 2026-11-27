namespace LibrarySystem.Dtos.BorrowerDtos
{
    public class GetBorrowerResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly MembershipDate { get; set; }
        public int ActiveLoansCount { get; set; }
    }
}
