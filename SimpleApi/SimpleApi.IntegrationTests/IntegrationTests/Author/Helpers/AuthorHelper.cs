using System.Net.Http.Json;
using SimpleApi.Application.Dto;

namespace SimpleApi.IntegrationTests.IntegrationTests.Author.Helpers;

public static class AuthorHelper
{
    private static readonly string _authorsControllerRoute = "/api/authors";

    public static Task<AuthorDto?> GetAuthorByIdAsync(
        int authorId,
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        return httpClient.GetFromJsonAsync<AuthorDto>(
            $"{_authorsControllerRoute}/{authorId}",
            cancellationToken);
    }

    public static async Task<AuthorDto> CreateAuthorAsync(
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        var authorDto = new AuthorDto
        {
            FirstName = $"John_{Guid.NewGuid()}",
            LastName = $"Doe_{Guid.NewGuid()}"
        };
        
        var response = await httpClient.PostAsJsonAsync(
            _authorsControllerRoute,
            authorDto,
            cancellationToken);
        
        var createdAuthorId = await response.Content.ReadFromJsonAsync<int>(cancellationToken);
        
        authorDto.Id = createdAuthorId;

        return authorDto;
    }
}
