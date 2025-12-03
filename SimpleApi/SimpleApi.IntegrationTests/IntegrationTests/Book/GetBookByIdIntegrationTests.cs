using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Book.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Book;

[Collection("SharedTestCollection")]
public class GetBookByIdIntegrationTests
{
    private const string BooksControllerRoute = "/api/books";

    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public GetBookByIdIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetBookById_WhenBookIsFound_ShouldReturnRequestedBook()
    {
        // Arrange
        var client = _factory.CreateClient();

        var bookDto = await BookHelper.CreateBookAsync(client, _cancellationToken);

        // Act
        var response = await client.GetAsync(
            $"{BooksControllerRoute}/{bookDto.Id}",
            _cancellationToken);

        var book = await response.Content.ReadFromJsonAsync<BookDto>(_cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        book.Should().NotBeNull();
        book.Should().BeEquivalentTo(bookDto);
    }

    [Theory]
    [InlineData(12345)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetBookById_WhenInvalidIdProvided_ShouldReturnNotFound(int bookId)
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync(
            $"{BooksControllerRoute}/{bookId}",
            _cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
