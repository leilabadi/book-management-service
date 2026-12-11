using BookManagement.Api.Dtos;
using BookManagement.Api.Entities;
using System.Collections.Concurrent;

namespace BookManagement.Api.Infrastructure;

public class BookRepository : IBookRepository
{
    private int _counter;
    private readonly ConcurrentDictionary<int, Book> _dic = [];

    public async Task<Book> AddBookAsync(AddBookRequest request, CancellationToken cancellationToken)
    {
        var id = Interlocked.Increment(ref _counter);

        var newBook = new Book(id, request.Title, request.Author, request.PublicationDate);

        _dic[id] = newBook;

        return newBook;
    }
}
