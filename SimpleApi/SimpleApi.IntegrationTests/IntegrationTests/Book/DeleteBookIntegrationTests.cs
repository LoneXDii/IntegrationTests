using System.Net;
using FluentAssertions;
using SimpleApi.IntegrationTests.IntegrationTests.Book.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Book;

[Collection("SharedTestCollection")]
public class DeleteBookIntegrationTests
{
    private const string BooksControllerRoute = "/api/books";

    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public DeleteBookIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task DeleteBook_WhenBookExists_ShouldDeleteBook()
    {
        // Arrange
        var client = _factory.CreateClient();
        var bookDto = await BookHelper.CreateBookAsync(client, _cancellationToken);

        // Act
        var response = await client.DeleteAsync(
            $"{BooksControllerRoute}/{bookDto.Id}",
            _cancellationToken);

        // Assert
        var getBookRequestStatusCode = await GetBookGetByIdRequestStatusCodeAsync(
            bookDto.Id,
            client,
            _cancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        getBookRequestStatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteBook_WhenBookNotExists_ShouldReturnNoContent()
    {
        // Arrange
        var client = _factory.CreateClient();
        var nonExistingBookId = 12345;

        // Act
        var response = await client.DeleteAsync(
            $"{BooksControllerRoute}/{nonExistingBookId}",
            _cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteBook_WhenInvalidIdProvided_ShouldReturnNotFound(int bookId)
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.DeleteAsync(
            $"{BooksControllerRoute}/{bookId}",
            _cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private async Task<HttpStatusCode> GetBookGetByIdRequestStatusCodeAsync(
        int bookId,
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync(
            $"{BooksControllerRoute}/{bookId}",
            cancellationToken);

        return response.StatusCode;
    }
}
