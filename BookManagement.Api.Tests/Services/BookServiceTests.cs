using BookManagement.Api.Dtos;
using BookManagement.Api.Entities;
using BookManagement.Api.Infrastructure;
using BookManagement.Api.Services;
using Moq;
using Shouldly;

namespace BookManagement.Api.Tests.Services;

public class BookServiceTests
{
    private readonly DateOnly _pastDate;
    private readonly Mock<IBookRepository> _bookRepositoryMock;
    private readonly BookService _sut;

    public BookServiceTests()
    {
        _pastDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-1));

        _bookRepositoryMock = new Mock<IBookRepository>();
        _bookRepositoryMock
            .Setup(m => m.AddBookAsync(It.IsAny<AddBookRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Book(1, "Book 1", "Author 1", _pastDate));

        _sut = new BookService(_bookRepositoryMock.Object);
    }

    [Fact]
    public async Task AddBookAsync_Success()
    {
        // Arrange
        var book = new AddBookRequest("Book 1", "Author 1", _pastDate);

        // Act
        var result = await _sut.AddBookAsync(book, TestContext.Current.CancellationToken);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(1);
    }
}
