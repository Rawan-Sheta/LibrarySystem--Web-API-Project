using LibrarySystem.Dtos.LoanDtos;

namespace LibrarySystem.Dtos.BorrowerDtos
{
    public class GetBorrowerDetailsResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly MembershipDate { get; set; }
        public List<GetLoanResponse> Loans { get; set; } = new();
    }
}
