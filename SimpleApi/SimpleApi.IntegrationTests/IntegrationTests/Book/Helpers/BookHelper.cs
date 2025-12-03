using System.Net.Http.Json;
using SimpleApi.Application.Dto;
using SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;

namespace SimpleApi.IntegrationTests.IntegrationTests.Book.Helpers;

public static class BookHelper
{
    private static readonly string _booksControllerRoute = "/api/books";

    public static Task<BookDto?> GetBookByIdAsync(
        int bookId,
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        return httpClient.GetFromJsonAsync<BookDto>(
            $"{_booksControllerRoute}/{bookId}",
            cancellationToken);
    }

    public static async Task<BookDto> CreateBookAsync(
        HttpClient httpClient,
        CancellationToken cancellationToken,
        int? authorId = null)
    {
        var actualAuthorId = authorId ?? await CreateAuthorAndGetIdAsync(httpClient, cancellationToken);

        var bookDto = new BookDto
        {
            Title = $"Title_{Guid.NewGuid()}",
            Description = $"Description_{Guid.NewGuid()}",
            Isbn = "978-1-4028-9462-6",
            AuthorId = actualAuthorId
        };

        var response = await httpClient.PostAsJsonAsync(
            _booksControllerRoute,
            bookDto,
            cancellationToken);

        var createdBookId = await response.Content.ReadFromJsonAsync<int>(cancellationToken);

        bookDto.Id = createdBookId;

        return bookDto;
    }

    private static async Task<int> CreateAuthorAndGetIdAsync(
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        var author = await AuthorHelper.CreateAuthorAsync(httpClient, cancellationToken);

        return author.Id;
    }
}


