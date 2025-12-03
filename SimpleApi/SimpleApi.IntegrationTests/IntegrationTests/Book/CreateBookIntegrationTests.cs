using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;
using SimpleApi.IntegrationTests.IntegrationTests.Book.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Book;

[Collection("SharedTestCollection")]
public class CreateBookIntegrationTests
{
    private const string BooksControllerRoute = "/api/books";

    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public CreateBookIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateBook_WhenValidBookDto_ShouldCreateBookAndReturnId()
    {
        // Arrange
        var client = _factory.CreateClient();
        var author = await AuthorHelper.CreateAuthorAsync(client, _cancellationToken);
        
        var validBookDto = new BookDto
        {
            Title = "Test title",
            Description = "Test description",
            Isbn = "978-1-4028-9462-6",
            AuthorId = author.Id
        };

        // Act
        var response = await client.PostAsJsonAsync(
            BooksControllerRoute,
            validBookDto,
            _cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var createdBookId = await response.Content.ReadFromJsonAsync<int>(_cancellationToken);
        var createdBook = await BookHelper.GetBookByIdAsync(createdBookId, client, _cancellationToken);

        createdBook.Should().NotBeNull();

        createdBook
            .Should()
            .BeEquivalentTo(validBookDto, opts => opts.Excluding(x => x.Id));

        createdBook.Id.Should().Be(createdBookId);
    }

    [Fact]
    public async Task CreateBook_WhenNonExistingAuthorId_ShouldReturnBadRequest()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        var validBookDto = new BookDto
        {
            Title = "Test title",
            Description = "Test description",
            Isbn = "978-1-4028-9462-6",
            AuthorId = 12345
        };

        // Act
        var response = await client.PostAsJsonAsync(
            BooksControllerRoute,
            validBookDto,
            _cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    
    public static IEnumerable<object[]> InvalidBookData => new List<object[]>
    {
        new object[]
        {
            new BookDto
            {
                Title = string.Empty,
                Description = "Description",
                Isbn = "978-1-4028-9462-6",
                AuthorId = 1
            }
        },
        new object[]
        {
            new BookDto
            {
                Title = "Title",
                Description = string.Empty,
                Isbn = "978-1-4028-9462-6",
                AuthorId = 1
            }
        },
        new object[]
        {
            new BookDto
            {
                Title = "Title",
                Description = "Description",
                Isbn = string.Empty,
                AuthorId = 1
            }
        },
        new object[]
        {
            new BookDto
            {
                Title = "Title",
                Description = "Description",
                Isbn = "invalid_isbn",
                AuthorId = 1
            }
        },
        new object[]
        {
            new BookDto
            {
                Title = "Title",
                Description = "Description",
                Isbn = "978-1-4028-9462-6",
                AuthorId = 0
            }
        }
    };

    [Theory]
    [MemberData(nameof(InvalidBookData))]
    public async Task CreateBook_WhenInvalidBookDto_ShouldReturnBadRequest(BookDto bookDto)
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            BooksControllerRoute,
            bookDto,
            _cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
