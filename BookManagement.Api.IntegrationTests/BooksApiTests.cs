using BookManagement.Api.Application.Book;
using BookManagement.Api.Features.Book;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using System.Net;
using System.Net.Http.Json;

namespace BookManagement.Api.IntegrationTests;

public class BooksApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string BaseUrl = "/api/v1/";
    private readonly HttpClient _httpClient;

    public BooksApiTests(WebApplicationFactory<Program> factory)
    {
        _httpClient = factory.CreateClient();
    }

    [Fact]
    public async Task AddAndGetBooksTest()
    {
        // Add 1st book
        var addRequest = new AddBookRequest("Book1", "Author1", DateTime.Today);
        HttpResponseMessage addResponse = await _httpClient.PostAsJsonAsync<AddBookRequest>(BaseUrl + "books", addRequest, TestContext.Current.CancellationToken);
        addResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var addResult = await addResponse.Content.ReadFromJsonAsync<AddBookResponse>(TestContext.Current.CancellationToken);
        addResult.ShouldNotBeNull();
        addResult.Id.ShouldBe(1);

        // Add 2nd book
        addRequest = new AddBookRequest("Book2", "Author2", DateTime.Today.AddDays(-4));
        addResponse = await _httpClient.PostAsJsonAsync<AddBookRequest>(BaseUrl + "books", addRequest, TestContext.Current.CancellationToken);
        addResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        addResult = await addResponse.Content.ReadFromJsonAsync<AddBookResponse>(TestContext.Current.CancellationToken);
        addResult.ShouldNotBeNull();
        addResult.Id.ShouldBe(2);

        // Get books
        HttpResponseMessage getResponse = await _httpClient.GetAsync(BaseUrl + "books", TestContext.Current.CancellationToken);
        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var getResult = await getResponse.Content.ReadFromJsonAsync<GetAllBooksResponse>(TestContext.Current.CancellationToken);
        getResult.ShouldNotBeNull();
        getResult.books.ShouldNotBeNull();
        getResult.books.Count.ShouldBe(2);
    }
}
