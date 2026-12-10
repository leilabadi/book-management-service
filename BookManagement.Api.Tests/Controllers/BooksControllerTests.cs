using BookManagement.Api.Controllers;
using BookManagement.Api.Features.Book;
using BookManagement.Api.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace BookManagement.Api.Tests.Controllers;

public class BooksControllerTests
{
    private readonly BookRepository _bookRepository;
    private readonly BooksController _sut;

    public BooksControllerTests()
    {
        _bookRepository = new BookRepository();
        _sut = new BooksController(NullLogger<BooksController>.Instance, _bookRepository);
    }

    [Fact]
    public async Task GetAll_Success()
    {
        // Arrange
        await _sut.AddBook(new AddBookRequest("Title", "Author", DateTime.Today));
        await _sut.AddBook(new AddBookRequest("Book", "Person", DateTime.Today.AddDays(-5)));

        // Act
        ActionResult<GetAllBooksResponse> result = await _sut.GetAllBooks();

        // Assert
        result.ShouldNotBeNull();
        result.Result.ShouldNotBeNull();

        var response = result.Result.ShouldBeOfType<OkObjectResult>();
        response.StatusCode.ShouldBe(StatusCodes.Status200OK);
        response.Value.ShouldNotBeNull();

        var getResponse = response.Value.ShouldBeOfType<GetAllBooksResponse>();
        getResponse.books.ShouldNotBeNull();
        getResponse.books.Count.ShouldBe(2);
    }

    [Fact]
    public async Task AddBook_Success()
    {
        // Arrange
        AddBookRequest request = new("Title", "Author", DateTime.Today);

        // Act
        ActionResult<AddBookResponse> result = await _sut.AddBook(request);

        // Assert
        result.ShouldNotBeNull();
        result.Result.ShouldNotBeNull();

        CreatedAtActionResult response = result.Result.ShouldBeOfType<CreatedAtActionResult>();
        response.StatusCode.ShouldBe(StatusCodes.Status201Created);
        response.Value.ShouldNotBeNull();

        var addResponse = response.Value.ShouldBeOfType<AddBookResponse>();
        addResponse.Id.ShouldBe(1);
    }

    [Fact]
    public async Task AddBook_Add2ndBook_Success()
    {
        // Arrange
        AddBookRequest request = new("Title", "Author", DateTime.Today);

        // Act
        ActionResult<AddBookResponse> result1 = await _sut.AddBook(request);
        ActionResult<AddBookResponse> result2 = await _sut.AddBook(request);

        // Assert - Result 1
        result1.ShouldNotBeNull();

        var response1 = result1.Result.ShouldBeOfType<CreatedAtActionResult>();
        response1.StatusCode.ShouldBe(StatusCodes.Status201Created);

        var addResponse1 = response1.Value.ShouldBeOfType<AddBookResponse>();
        addResponse1.Id.ShouldBe(1);

        // Assert - Result 2
        result2.ShouldNotBeNull();

        var response2 = result2.Result.ShouldBeOfType<CreatedAtActionResult>();
        response2.StatusCode.ShouldBe(StatusCodes.Status201Created);

        var addResponse2 = response2.Value.ShouldBeOfType<AddBookResponse>();
        addResponse2.Id.ShouldBe(2);
    }
}
