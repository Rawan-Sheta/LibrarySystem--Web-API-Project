using LibrarySystem.Dtos.BookDtos;

namespace LibrarySystem.Dtos.AuthorDtos
{
    public class GetAuthorDetailsResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public List<GetBookResponse> Books { get; set; } = new();
    }
}
