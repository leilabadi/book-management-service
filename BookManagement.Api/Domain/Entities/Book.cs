namespace BookManagement.Api.Domain.Entities;

public class Book
{
    public int Id { get; }
    public string Title { get; }
    public string Author { get; }
    public DateTime PublicationDate { get; }

    public Book(int id, string title, string author, DateTime publicationDate)
    {
        Id = id;
        Title = title;
        Author = author;
        PublicationDate = publicationDate;
    }
}
