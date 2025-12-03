using SimpleApi.Application.Dto;
using SimpleApi.Application.Exceptions;
using SimpleApi.Application.Services.Interfaces;
using SimpleApi.Domain.Entities;
using SimpleApi.Domain.Interfaces;

namespace SimpleApi.Application.Services.Implementations;

public class BookService : IBookService
{
    private readonly IRepository<Book> _repository;

    public BookService(IRepository<Book> repository)
    {
        _repository = repository;
    }

    public async Task<List<BookDto>> GetAllBooksAsync(CancellationToken cancellationToken)
    {
        var books = await _repository.GetAllAsync(cancellationToken);

        return books.Select(MapToBookDto).ToList()!;
    }

    public async Task<List<BookDto>> GetAllBooksByAuthorIdAsync(int authorId, CancellationToken cancellationToken)
    {
        var books = await _repository.FilterAsync(b => b.AuthorId == authorId, cancellationToken);

        return books.Select(MapToBookDto).ToList()!;
    }

    public async Task<BookDto> GetBookByIdAsync(int id, CancellationToken cancellationToken)
    {
        var book = await _repository.GetFirstAsync(x => x.Id == id, cancellationToken);
        
        if (book is null)
        {
            throw new NotFoundException("Requested book was not found");
        }
        
        return MapToBookDto(book);
    }

    public async Task<int> CreateBookAsync(BookDto bookDto, CancellationToken cancellationToken)
    {
        var book = new Book
        {
            Id = bookDto.Id,
            AuthorId = bookDto.AuthorId,
            Title = bookDto.Title,
            Description = bookDto.Description,
            Isbn = bookDto.Isbn,
        };
        
        var bookEntity = await _repository.AddAsync(book, cancellationToken);
        
        return bookEntity.Id;
    }

    public async Task UpdateBookAsync(BookDto bookDto, CancellationToken cancellationToken)
    {
        var book = new Book
        {
            Id = bookDto.Id,
            AuthorId = bookDto.AuthorId,
            Title = bookDto.Title,
            Description = bookDto.Description,
            Isbn = bookDto.Isbn,
        };
        
        await _repository.UpdateAsync(book, cancellationToken);
    }

    public async Task DeleteBookAsync(int id, CancellationToken cancellationToken)
    {
        var book = await _repository.GetFirstAsync(b => b.Id == id, cancellationToken);

        if (book is not null)
        {
            await _repository.DeleteAsync(book, cancellationToken);
        }
    }

    private BookDto? MapToBookDto(Book? book)
    {
        if (book is null)
        {
            return null;
        }
        
        return new BookDto
        {
            Id = book.Id,
            AuthorId = book.AuthorId,
            Description = book.Description,
            Title = book.Title,
            Isbn = book.Isbn
        };
    }
}
