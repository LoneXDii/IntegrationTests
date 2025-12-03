using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;
using SimpleApi.IntegrationTests.IntegrationTests.Book.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Book;

[Collection("SharedTestCollection")]
public class GetBooksByAuthorIdIntegrationTests
{
    private const string BooksByAuthorControllerRoute = "/api/books/api/authors";

    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public GetBooksByAuthorIdIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetBooksByAuthorId_WhenBooksExistForAuthor_ReturnsBooksForAuthor()
    {
        // Arrange
        var client = _factory.CreateClient();

        var author = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);

        var firstBook = await BookHelper.CreateBookAsync(client, _cancellationToken, author.Id);
        var secondBook = await BookHelper.CreateBookAsync(client, _cancellationToken, author.Id);

        var otherAuthor = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);
        await BookHelper.CreateBookAsync(client, _cancellationToken, otherAuthor.Id);

        // Act
        var response = await client.GetAsync(
            $"{BooksByAuthorControllerRoute}/{author.Id}/books",
            _cancellationToken);

        // Assert
        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>(_cancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        books.Should().NotBeNull();
        books.Should().NotBeEmpty();

        books.Should().ContainEquivalentOf(firstBook);
        books.Should().ContainEquivalentOf(secondBook);

        books.Should().OnlyContain(b => b.AuthorId == author.Id);
    }
}
