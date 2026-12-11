using BookManagement.Api.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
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
}
