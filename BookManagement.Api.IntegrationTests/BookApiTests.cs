using BookManagement.Api.Dtos;
using BookManagement.Api.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using System.Collections;
using System.Net;
using System.Net.Http.Json;

namespace BookManagement.Api.IntegrationTests;

public class BookApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string BaseUrl = "/api/v1/";
    private readonly DateOnly _pastDate;
    private readonly HttpClient _httpClient;

    public BookApiTests(WebApplicationFactory<Program> factory)
    {
        _pastDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-1));

        _httpClient = factory.CreateClient();
    }

    [Fact]
    public async Task AddBook_Success()
    {
        // Arrange
        var request = new AddBookRequest("Book 1", "Author 1", _pastDate);

        // Act
        var response = await _httpClient.PostAsJsonAsync<AddBookRequest>(BaseUrl + "books", request, TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task AddBook_Concurrent()
    {
        // Arrange
        const int numberOfRequests = 100;

        var requests = Enumerable
            .Range(1, numberOfRequests)
            .Select(i => new AddBookRequest("Book-" + i, "Author", _pastDate));

        // Act
        var tasks = requests
            .Select(request => _httpClient.PostAsJsonAsync(BaseUrl + "Books", request, TestContext.Current.CancellationToken));

        var responses = await Task.WhenAll(tasks);

        // Assert
        responses.ShouldAllBe(r => r.StatusCode == HttpStatusCode.Created);

        Dictionary<int, Book> dic = [];
        foreach (var response in responses)
        {
            Book? book = await response.Content.ReadFromJsonAsync<Book>(TestContext.Current.CancellationToken);
            book.ShouldNotBeNull();
            Assert.False(dic.ContainsKey(book.Id));
            dic[book.Id] = book;
        }
        dic.Count.ShouldBe(numberOfRequests);
    }
}
