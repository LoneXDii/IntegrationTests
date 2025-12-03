using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Author;

[Collection("SharedTestCollection")]
public class UpdateAuthorIntegrationTests
{
    private const string AuthorsControllerRoute = "/api/authors";
    
    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;
    
    public UpdateAuthorIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task UpdateAuthor_WhenValidDataProvided_ShouldUpdateAuthor()
    {
        // Arrange
        var client = _factory.CreateClient();
        var author = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);

        var authorDto = new AuthorDto
        {
            FirstName = Guid.NewGuid().ToString(),
            LastName = Guid.NewGuid().ToString(),
        };
        
        // Act
        var response = await client.PutAsJsonAsync(
            $"{AuthorsControllerRoute}/{author.Id}",
            authorDto,
            _cancellationToken);
        
        // Assert
        var updatedAuthor = await AuthorHelper.GetAuthorByIdAsync(author.Id, client, _cancellationToken);
        
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        
        updatedAuthor.Should().BeEquivalentTo(authorDto, opt => opt.Excluding(x => x.Id));
        updatedAuthor.Should().NotBeEquivalentTo(author, opt => opt.Excluding(x => x.Id));
        updatedAuthor.Id.Should().Be(author.Id);
    }
    
    [Theory]
    [InlineData(12345)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateAuthor_WhenInvalidIdProvided_ShouldReturnNotFound(int authorId)
    {
        // Arrange
        var client = _factory.CreateClient();
        var authorDto = new AuthorDto
        {
            FirstName = "John",
            LastName = "Doe"
        };
        
        // Act
        var response = await client.PutAsJsonAsync(
            $"{AuthorsControllerRoute}/{authorId}",
            authorDto,
            _cancellationToken);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    public static IEnumerable<object[]> InvalidAuthorData => new List<object[]>
    {
        new object[] { new AuthorDto { FirstName = "", LastName = "Doe" } },
        new object[] { new AuthorDto { FirstName = "John", LastName = "" } },
        new object[] { new AuthorDto { FirstName = null, LastName = "Doe" } },
        new object[] { new AuthorDto { FirstName = "John", LastName = null } }
    };
    
    [Theory]
    [MemberData(nameof(InvalidAuthorData))]
    public async Task UpdateAuthor_WhenInvalidAuthorDto_ShouldReturnBadRequest(AuthorDto authorDto)
    {
        // Arrange
        var client = _factory.CreateClient();
        var author = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);
        
        // Act
        var response = await client.PutAsJsonAsync(
            $"{AuthorsControllerRoute}/{author.Id}",
            authorDto,
            _cancellationToken);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
