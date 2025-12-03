using System.Net;
using FluentAssertions;
using SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Author;

[Collection("SharedTestCollection")]
public class DeleteAuthorIntegrationTests
{
    private const string AuthorsControllerRoute = "/api/authors";
    
    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public DeleteAuthorIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task DeleteAuthor_WhenAuthorExists_ShouldDeleteAuthor()
    {
        // Arrange
        var client = _factory.CreateClient();
        var authorDto = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);
        
        // Act
        var response = await client.DeleteAsync(
            $"{AuthorsControllerRoute}/{authorDto.Id}",
            _cancellationToken);
        
        // Assert
        var getAuthorRequestStatusCode = await GetAuthorGetByIdRequestStatusCodeAsync(
            authorDto.Id,
            client,
            _cancellationToken);
        
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        getAuthorRequestStatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteAuthor_WhenAuthorNotExists_ShouldReturnNoContent()
    {
        // Arrange
        var client = _factory.CreateClient();
        var nonExistingAuthorId = 12345;
        
        // Act
        var response = await client.DeleteAsync(
            $"{AuthorsControllerRoute}/{nonExistingAuthorId}",
            _cancellationToken);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteAuthor_WhenInvalidIdProvided_ShouldReturnNotFound(int authorId)
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.DeleteAsync(
            $"{AuthorsControllerRoute}/{authorId}",
            _cancellationToken);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    private async Task<HttpStatusCode> GetAuthorGetByIdRequestStatusCodeAsync(
        int authorId,
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync(
            $"{AuthorsControllerRoute}/{authorId}",
            cancellationToken);
        
        return response.StatusCode;
    }
}
