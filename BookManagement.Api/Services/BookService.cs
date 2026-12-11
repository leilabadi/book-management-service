using BookManagement.Api.Dtos;
using BookManagement.Api.Entities;
using BookManagement.Api.Infrastructure;
using FluentValidation;

namespace BookManagement.Api.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<Book> AddBookAsync(AddBookRequest request, CancellationToken cancellationToken)
    {
        return await _bookRepository.AddBookAsync(request, cancellationToken);
    }
}
