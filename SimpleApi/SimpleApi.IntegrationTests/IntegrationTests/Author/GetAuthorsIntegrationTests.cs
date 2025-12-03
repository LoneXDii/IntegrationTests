using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Author;

[Collection("SharedTestCollection")]
public class GetAuthorsIntegrationTests
{
    private const string AuthorsControllerRoute = "/api/authors";
    
    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public GetAuthorsIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAuthors_WhenAuthorsExist_ReturnsAllAuthors()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        var firstAuthor = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);
        var secondAuthor = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);
        
        // Act
        var response = await client.GetAsync(AuthorsControllerRoute, _cancellationToken);
        
        // Assert
        var authors = await response.Content.ReadFromJsonAsync<List<AuthorDto>>(_cancellationToken);
        
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        authors.Should().NotBeNull();
        authors.Should().NotBeEmpty();
        
        authors.Should().ContainEquivalentOf(firstAuthor);
        authors.Should().ContainEquivalentOf(secondAuthor);
    }
}
