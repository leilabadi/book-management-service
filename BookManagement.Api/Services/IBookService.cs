using BookManagement.Api.Dtos;
using BookManagement.Api.Entities;

namespace BookManagement.Api.Services;

public interface IBookService
{
    Task<Book> AddBookAsync(AddBookRequest request, CancellationToken cancellationToken);
}
