using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.LoanDtos
{
    public class ReturnBookRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "BookId must be a valid id.")]
        public int BookId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "BorrowerId must be a valid id.")]
        public int BorrowerId { get; set; }
    }
}
