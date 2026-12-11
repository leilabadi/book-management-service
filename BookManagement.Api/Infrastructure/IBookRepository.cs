using BookManagement.Api.Dtos;
using BookManagement.Api.Entities;

namespace BookManagement.Api.Infrastructure;

public interface IBookRepository
{
    Task<Book> AddBookAsync(AddBookRequest request, CancellationToken cancellationToken);
}