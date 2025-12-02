using SimpleApi.Application.Dto;

namespace SimpleApi.Application.Services.Interfaces;

public interface IBookService
{
    Task<List<BookDto>> GetAllBooksAsync(CancellationToken cancellationToken);
    Task<List<BookDto>> GetAllBooksByAuthorIdAsync(int authorId, CancellationToken cancellationToken);
    Task<BookDto> GetBookByIdAsync(int id, CancellationToken cancellationToken);
    Task<int> CreateBookAsync(BookDto authorDto, CancellationToken cancellationToken);
    Task UpdateBookAsync(BookDto authorDto, CancellationToken cancellationToken);
    Task DeleteBookAsync(int id, CancellationToken cancellationToken);
}
