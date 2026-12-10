namespace BookManagement.Api.Features.Book;

public record AddBookRequest(string Title, string Author, DateTime PublicationDate);
