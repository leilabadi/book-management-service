namespace BookManagement.Api.Application.Book;

public record GetAllBooksResultDto(List<GetAllBooksResultDto.Item> List)
{
    public record Item(int Id, string Title, string Author, DateTime PublicationDate);
}

