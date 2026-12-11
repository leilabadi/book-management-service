namespace BookManagement.Api.Dtos;

public record AddBookRequest(string Title, string Author, DateOnly PublicationDate);
public record UpdateBookRequest(string Title, string Author, DateOnly PublicationDate);
