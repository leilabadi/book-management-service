using BookManagement.Api.Controllers;
using BookManagement.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using Moq;
using BookManagement.Api.Services;
using BookManagement.Api.Entities;
using Microsoft.AspNetCore.Http;
using FluentValidation;
using FluentValidation.Results;

namespace BookManagement.Api.Tests.Controllers;

public class BooksControllerTests
{
    private readonly DateOnly _pastDate;
    private readonly Mock<IBookService> _bookServiceMock;
    private readonly Mock<IValidator<AddBookRequest>> _bookValidatorMock;
    private readonly BooksController _sut;

    public BooksControllerTests()
    {
        _pastDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-1));

        _bookServiceMock = new Mock<IBookService>();
        _bookServiceMock
            .Setup(m => m.AddBookAsync(It.IsAny<AddBookRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Book(1, "Book 1", "Author 1", _pastDate));

        _bookValidatorMock = new Mock<IValidator<AddBookRequest>>();
        _bookValidatorMock
            .Setup(m => m.Validate(It.IsAny<AddBookRequest>()))
            .Returns(new ValidationResult());

        _sut = new BooksController(NullLogger<BooksController>.Instance, _bookServiceMock.Object, _bookValidatorMock.Object);
    }

    [Fact]
    public async Task AddBookTest_Success()
    {
        // Arrange
        var request = new AddBookRequest("Book 1", "Author 1", _pastDate);

        // Act
        var response = await _sut.AddBook(request, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        var created = response.Result.ShouldBeOfType<CreatedAtActionResult>();
        created.StatusCode.ShouldBe(StatusCodes.Status201Created);
        created.Value.ShouldNotBeNull();
        var book = created.Value.ShouldBeOfType<Book>();
        book.Id.ShouldBe(1);
    }


    /*[Fact]
    public async Task GetBookTest_Success()
    {
        // Arrange
        int id = 1;

        // Act
        var response = await _sut.GetBook(id);

        // Assert
        response.ShouldNotBeNull();
    }*/
}
