using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Author;

[Collection("SharedTestCollection")]
public class GetAuthorByIdIntegrationTests
{
    private const string AuthorsControllerRoute = "/api/authors";
    
    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public GetAuthorByIdIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAuthorById_WhenAuthorIsFound_ShouldReturnRequestedAuthor()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        var authorDto = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);
        
        // Act
        var response = await client.GetAsync(
            $"{AuthorsControllerRoute}/{authorDto.Id}",
            _cancellationToken);
        
        var author = await response.Content.ReadFromJsonAsync<AuthorDto>(_cancellationToken);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        author.Should().NotBeNull();
        author.Should().BeEquivalentTo(authorDto);
    }

    [Theory]
    [InlineData(12345)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetAuthorById_WhenInvalidIdProvided_ShouldReturnNotFound(int authorId)
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.GetAsync(
            $"{AuthorsControllerRoute}/{authorId}",
            _cancellationToken);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
