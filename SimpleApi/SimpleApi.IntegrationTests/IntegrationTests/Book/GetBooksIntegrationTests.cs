using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Book.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Book;

[Collection("SharedTestCollection")]
public class GetBooksIntegrationTests
{
    private const string BooksControllerRoute = "/api/books";

    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public GetBooksIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetBooks_WhenBooksExist_ReturnsAllBooks()
    {
        // Arrange
        var client = _factory.CreateClient();

        var firstBook = await BookHelper.CreateBookAsync(client, _cancellationToken);
        var secondBook = await BookHelper.CreateBookAsync(client, _cancellationToken);

        // Act
        var response = await client.GetAsync(BooksControllerRoute, _cancellationToken);

        // Assert
        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>(_cancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        books.Should().NotBeNull();
        books.Should().NotBeEmpty();

        books.Should().ContainEquivalentOf(firstBook);
        books.Should().ContainEquivalentOf(secondBook);
    }
}
