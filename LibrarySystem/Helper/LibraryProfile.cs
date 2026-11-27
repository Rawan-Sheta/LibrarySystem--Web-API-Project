using AutoMapper;
using LibrarySystem.Dtos.AuthorDtos;
using LibrarySystem.Dtos.BookDtos;
using LibrarySystem.Dtos.BorrowerDtos;
using LibrarySystem.Dtos.LoanDtos;
using LibrarySystem.Entities;

namespace LibrarySystem.Helper
{
    public class LibraryProfile : Profile
    {
        public LibraryProfile()
        {
            // Author
            CreateMap<Author, GetAuthorResponse>()
                .ForMember(dest => dest.BooksCount, opt => opt.MapFrom(src => src.Books.Count));
            CreateMap<Author, GetAuthorDetailsResponse>();
            CreateMap<CreateAuthorRequest, Author>();
            CreateMap<UpdateAuthorRequest, Author>();

            // Book
            CreateMap<Book, GetBookResponse>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name))
                .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => !src.Loans.Any(l => l.ReturnDate == null)));
            CreateMap<CreateBookRequest, Book>();
            CreateMap<UpdateBookRequest, Book>();

            // Borrower
            CreateMap<Borrower, GetBorrowerResponse>()
                .ForMember(dest => dest.ActiveLoansCount, opt => opt.MapFrom(src => src.Loans.Count(l => l.ReturnDate == null)));
            CreateMap<Borrower, GetBorrowerDetailsResponse>();
            CreateMap<UpdateBorrowerRequest, Borrower>();

            // Loan
            CreateMap<Loan, GetLoanResponse>()
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book.Title))
                .ForMember(dest => dest.BorrowerName, opt => opt.MapFrom(src => src.Borrower.Name))
                .ForMember(dest => dest.IsReturned, opt => opt.MapFrom(src => src.ReturnDate != null));
        }
    }
}
