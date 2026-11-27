namespace LibrarySystem.Entities
{
    public class Book : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;

        // Many-to-One: Book => Author
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        // Many-to-Many: Book <=> Borrower (through Loan)
        public ICollection<Loan> Loans { get; set; } = new HashSet<Loan>();
    }
}
