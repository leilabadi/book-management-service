using BookManagement.Api.Dtos;
using BookManagement.Api.Entities;
using BookManagement.Api.Services;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BookManagement.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class BooksController : ControllerBase
{
    private readonly ILogger<BooksController> _logger;
    private readonly IBookService _bookService;
    private readonly IValidator<AddBookRequest> _validator;

    public BooksController(ILogger<BooksController> logger, IBookService bookService, IValidator<AddBookRequest> validator)
    {
        _logger = logger;
        _bookService = bookService;
        _validator = validator;
    }

    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetAllBooks(CancellationToken cancellationToken)
    {
        // Do something
        throw new NotImplementedException();
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Book>> GetBook(int Id, CancellationToken cancellationToken)
    {
        // Do something
        throw new NotImplementedException();
    }

    [HttpPost]
    public async Task<ActionResult<Book>> AddBook([FromBody] AddBookRequest request, CancellationToken cancellationToken)
    {
        if (request == null)
        {
            return BadRequest();
        }

        ValidationResult validationResult = _validator.Validate(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(x => x.ErrorMessage)
                .ToArray();

            return ValidationProblem(string.Join(' ', errors));
        }

        var book = await _bookService.AddBookAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    [HttpPut("{id}")]
    public Task<ActionResult<Book>> UpdateBook(int id, [FromBody] UpdateBookRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteBook(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}