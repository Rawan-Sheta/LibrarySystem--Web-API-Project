using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.BorrowerDtos
{
    public class UpdateBorrowerRequest
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateOnly MembershipDate { get; set; }
    }
}
