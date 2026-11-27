namespace LibrarySystem.Entities
{
    // Join Table between Book and Borrower - Composite Key (BookId, BorrowerId, LoanDate)
    // LoanDate is part of the key so the same borrower can borrow the same book again later.
    public class Loan
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int BorrowerId { get; set; }
        public Borrower Borrower { get; set; } = null!;

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }   // null => book is still on loan
    }
}
