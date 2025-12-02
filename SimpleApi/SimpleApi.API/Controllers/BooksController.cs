using Microsoft.AspNetCore.Mvc;
using SimpleApi.Application.Dto;
using SimpleApi.Application.Services.Interfaces;

namespace SimpleApi.API.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetBooks(CancellationToken cancellationToken)
    {
        var books = await _bookService.GetAllBooksAsync(cancellationToken);
        
        return Ok(books);
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetBookById([FromRoute]int id, CancellationToken cancellationToken)
    {
        var book = await _bookService.GetBookByIdAsync(id, cancellationToken);
        
        return Ok(book);
    }

    [HttpGet("api/authors/{id:int:min(1)}/books")]
    public async Task<IActionResult> GetBooksByAuthorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        var books = await _bookService.GetAllBooksByAuthorIdAsync(id, cancellationToken);
        
        return Ok(books);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateBook([FromBody] BookDto book, CancellationToken cancellationToken)
    {
        var id = await _bookService.CreateBookAsync(book, cancellationToken);
        
        return Ok(id);
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> UpdateBook(
        [FromRoute] int id,
        [FromBody] BookDto book,
        CancellationToken cancellationToken)
    {
        book.Id = id;
        
        await _bookService.UpdateBookAsync(book, cancellationToken);
        
        return NoContent();
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> DeleteBook([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _bookService.DeleteBookAsync(id, cancellationToken);
        
        return NoContent();
    }
}
