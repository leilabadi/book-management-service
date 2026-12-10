using BookManagement.Api.Application.Book;
using BookManagement.Api.Domain.Entities;
using BookManagement.Api.Features.Book;
using BookManagement.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace BookManagement.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class BooksController
(
    ILogger<BooksController> logger,
    BookRepository bookRepository
) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<GetAllBooksResponse>> GetAllBooks()
    {
        var result = await bookRepository.GetAllBooksAsync();

        var list = result.List
            .Select(b => new GetAllBooksResponse.Book(b.Id, b.Title, b.Author, b.PublicationDate))
            .ToList();

        return Ok(new GetAllBooksResponse(list));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetBookResponse>> GetBook(int id)
    {
        throw new NotImplementedException();
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<AddBookResponse>> AddBook(AddBookRequest request)
    {
        AddBookDto bookDto = new(request.Title, request.Author, request.PublicationDate);

        AddBookResultDto result = await bookRepository.AddBookAsync(bookDto);

        logger.LogInformation("Book with {id} created.", result.Id);

        return CreatedAtAction(nameof(GetBook), new { id = result.Id }, new AddBookResponse(result.Id));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBook(int id, UpdateBookRequest request)
    {
        throw new NotImplementedException();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBook(int id)
    {
        throw new NotImplementedException();
    }
}