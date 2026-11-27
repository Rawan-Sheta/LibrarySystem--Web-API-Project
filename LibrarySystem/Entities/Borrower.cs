namespace LibrarySystem.Entities
{
    public class Borrower : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public DateOnly MembershipDate { get; set; }

        // Many-to-Many: Borrower <=> Book (through Loan)
        public ICollection<Loan> Loans { get; set; } = new HashSet<Loan>();
    }
}
