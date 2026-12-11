namespace BookManagement.Api.Entities;

public class Book
{
    public int Id { get; init; }
    public string Title { get; init; }
    public string Author { get; init; }
    public DateOnly PublicationDate { get; init; }

    public Book(int id, string title, string author, DateOnly publicationDate)
    {
        Id = id;
        Title = title;
        Author = author;
        PublicationDate = publicationDate;
    }
}
