using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.BookDtos
{
    public class UpdateBookRequest
    {
        [Required, StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(20, MinimumLength = 10)]
        public string ISBN { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "AuthorId must be a valid id.")]
        public int AuthorId { get; set; }
    }
}
