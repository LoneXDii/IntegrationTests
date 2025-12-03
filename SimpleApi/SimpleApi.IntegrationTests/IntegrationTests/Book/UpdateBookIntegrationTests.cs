using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Book.Helpers;
using SimpleApi.IntegrationTests.TestInfrastructure;

namespace SimpleApi.IntegrationTests.IntegrationTests.Book;

[Collection("SharedTestCollection")]
public class UpdateBookIntegrationTests
{
    private const string BooksControllerRoute = "/api/books";

    private readonly CustomWebApplicationFactory _factory;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public UpdateBookIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task UpdateBook_WhenValidDataProvided_ShouldUpdateBook()
    {
        // Arrange
        var client = _factory.CreateClient();
        var book = await BookHelper.CreateBookAsync(client, _cancellationToken);

        var bookDto = new BookDto
        {
            Title = $"UpdatedTitle_{Guid.NewGuid()}",
            Description = $"UpdatedDescription_{Guid.NewGuid()}",
            Isbn = "978-1-4028-9462-6",
            AuthorId = book.AuthorId
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"{BooksControllerRoute}/{book.Id}",
            bookDto,
            _cancellationToken);

        // Assert
        var updatedBook = await BookHelper.GetBookByIdAsync(book.Id, client, _cancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        updatedBook.Should().BeEquivalentTo(bookDto, opt => opt.Excluding(x => x.Id));
        updatedBook.Should().NotBeEquivalentTo(book, opt => opt.Excluding(x => x.Id));
        updatedBook!.Id.Should().Be(book.Id);
    }

    [Theory]
    [InlineData(12345)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateBook_WhenInvalidIdProvided_ShouldReturnNotFound(int bookId)
    {
        // Arrange
        var client = _factory.CreateClient();
        var bookDto = new BookDto
        {
            Title = "Title",
            Description = "Description",
            Isbn = "978-1-4028-9462-6",
            AuthorId = 1
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"{BooksControllerRoute}/{bookId}",
            bookDto,
            _cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateBook_WhenNonExistingAuthorId_ShouldReturnBadRequest()
    {
        // Arrange
        var client = _factory.CreateClient();
        var book = await BookHelper.CreateBookAsync(client, _cancellationToken);
        
        var bookDto = new BookDto
        {
            Title = "Title",
            Description = "Description",
            Isbn = "978-1-4028-9462-6",
            AuthorId = 12345
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"{BooksControllerRoute}/{book.Id}",
            bookDto,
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
    public async Task UpdateBook_WhenInvalidBookDto_ShouldReturnBadRequest(BookDto bookDto)
    {
        // Arrange
        var client = _factory.CreateClient();
        var book = await BookHelper.CreateBookAsync(client, _cancellationToken);

        // Act
        var response = await client.PutAsJsonAsync(
            $"{BooksControllerRoute}/{book.Id}",
            bookDto,
            _cancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
