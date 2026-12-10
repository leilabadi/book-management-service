namespace BookManagement.Api.Application.Book;

public record AddBookResultDto(int Id, string Title, string Author, DateTime PublicationDate);
