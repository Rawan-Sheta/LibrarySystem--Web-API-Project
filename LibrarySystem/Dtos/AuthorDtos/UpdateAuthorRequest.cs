using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.AuthorDtos
{
    public class UpdateAuthorRequest
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateOnly BirthDate { get; set; }
    }
}
