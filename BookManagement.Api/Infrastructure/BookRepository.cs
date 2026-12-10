using BookManagement.Api.Application.Book;
using BookManagement.Api.Domain.Entities;
using System.Collections.Concurrent;

namespace BookManagement.Api.Infrastructure;

public class BookRepository
{
    private int _counter;
    private readonly ConcurrentDictionary<int, Book> _dic = [];

    public async Task<AddBookResultDto> AddBookAsync(AddBookDto bookDto)
    {
        var id = Interlocked.Increment(ref _counter);

        Book book = new(id, bookDto.Title, bookDto.Author, bookDto.PublicationDate);

        _dic[id] = book;

        return new AddBookResultDto(book.Id, book.Title, book.Author, book.PublicationDate);
    }

    public async Task<GetAllBooksResultDto> GetAllBooksAsync()
    {
        var items = _dic.Values
            .Select(b => new GetAllBooksResultDto.Item(b.Id, b.Title, b.Author, b.PublicationDate))
            .ToList();

        return new GetAllBooksResultDto(items);
    }
}
