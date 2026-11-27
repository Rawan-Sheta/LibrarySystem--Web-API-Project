using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.BorrowerDtos
{
    public class CreateBorrowerRequest
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        // Optional - defaults to today
        public DateOnly? MembershipDate { get; set; }
    }
}
