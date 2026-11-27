namespace LibrarySystem.Dtos.AuthorDtos
{
    public class GetAuthorResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public int BooksCount { get; set; }
    }
}
