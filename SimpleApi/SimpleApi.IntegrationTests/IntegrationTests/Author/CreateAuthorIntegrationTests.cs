using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Author;

[Collection("SharedTestCollection")]
public class CreateAuthorIntegrationTests
{
    private const string AuthorsControllerRoute = "/api/authors";
    
    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public CreateAuthorIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateAuthor_WhenValidAuthorDto_ShouldCreateAuthorAndReturnId()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        var validAuthorDto = new AuthorDto
        {
            FirstName = "John",
            LastName = "Doe",
        };
        
        // Act
        var response = await client.PostAsJsonAsync(
            AuthorsControllerRoute,
            validAuthorDto,
            _cancellationToken);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var createdAuthorId = await response.Content.ReadFromJsonAsync<int>(_cancellationToken);
        var createdAuthor = await AuthorHelper.GetAuthorByIdAsync(createdAuthorId, client, _cancellationToken);
        
        createdAuthor.Should().NotBeNull();
        
        createdAuthor
            .Should()
            .BeEquivalentTo(validAuthorDto, opts => opts.Excluding(x => x.Id));
        
        createdAuthor.Id.Should().Be(createdAuthorId);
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
    public async Task CreateAuthor_WhenInvalidAuthorDto_ShouldReturnBadRequest(AuthorDto authorDto)
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.PostAsJsonAsync(
            AuthorsControllerRoute,
            authorDto,
            _cancellationToken);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
