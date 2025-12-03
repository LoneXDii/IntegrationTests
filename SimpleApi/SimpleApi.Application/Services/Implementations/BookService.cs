using SimpleApi.Application.Dto;
using SimpleApi.Application.Exceptions;
using SimpleApi.Application.Services.Interfaces;
using SimpleApi.Domain.Entities;
using SimpleApi.Domain.Interfaces;

namespace SimpleApi.Application.Services.Implementations;

public class BookService : IBookService
{
    private readonly IRepository<Book> _bookRepository;
    private readonly IRepository<Author> _authorRepository;

    public BookService(
        IRepository<Book> bookRepository,
        IRepository<Author> authorRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
    }

    public async Task<List<BookDto>> GetAllBooksAsync(CancellationToken cancellationToken)
    {
        var books = await _bookRepository.GetAllAsync(cancellationToken);

        return books.Select(MapToBookDto).ToList();
    }

    public async Task<List<BookDto>> GetAllBooksByAuthorIdAsync(int authorId, CancellationToken cancellationToken)
    {
        var books = await _bookRepository.FilterAsync(b => b.AuthorId == authorId, cancellationToken);

        return books.Select(MapToBookDto).ToList();
    }

    public async Task<BookDto> GetBookByIdAsync(int id, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetFirstAsync(x => x.Id == id, cancellationToken);
        
        if (book is null)
        {
            throw new NotFoundException("Requested book was not found");
        }
        
        return MapToBookDto(book);
    }

    public async Task<int> CreateBookAsync(BookDto bookDto, CancellationToken cancellationToken)
    {
        var isAuthorExist = await _authorRepository.AnyAsync(x => x.Id == bookDto.AuthorId, cancellationToken);

        if (!isAuthorExist)
        {
            throw new BadRequestException("Requested author not exist");
        }
        
        var book = new Book
        {
            Id = bookDto.Id,
            AuthorId = bookDto.AuthorId,
            Title = bookDto.Title,
            Description = bookDto.Description,
            Isbn = bookDto.Isbn,
        };
        
        var bookEntity = await _bookRepository.AddAsync(book, cancellationToken);
        
        return bookEntity.Id;
    }

    public async Task UpdateBookAsync(BookDto bookDto, CancellationToken cancellationToken)
    {
        var isBookExist = await _bookRepository.AnyAsync(a => a.Id == bookDto.Id, cancellationToken);

        if (!isBookExist)
        {
            throw new NotFoundException("Requested book was not found");
        }
        
        var isAuthorExist = await _authorRepository.AnyAsync(x => x.Id == bookDto.AuthorId, cancellationToken);

        if (!isAuthorExist)
        {
            throw new BadRequestException("Requested author not exist");
        }
        
        var book = new Book
        {
            Id = bookDto.Id,
            AuthorId = bookDto.AuthorId,
            Title = bookDto.Title,
            Description = bookDto.Description,
            Isbn = bookDto.Isbn,
        };
        
        await _bookRepository.UpdateAsync(book, cancellationToken);
    }

    public async Task DeleteBookAsync(int id, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetFirstAsync(b => b.Id == id, cancellationToken);

        if (book is not null)
        {
            await _bookRepository.DeleteAsync(book, cancellationToken);
        }
    }

    private BookDto MapToBookDto(Book book)
    {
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
