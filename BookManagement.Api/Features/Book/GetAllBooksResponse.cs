namespace BookManagement.Api.Features.Book;

public record GetAllBooksResponse(List<GetAllBooksResponse.Book> books)
{
    public record Book(int Id, string Title, string Author, DateTime PublicationDate);
}