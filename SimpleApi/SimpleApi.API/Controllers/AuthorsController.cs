using Microsoft.AspNetCore.Mvc;
using SimpleApi.Application.Dto;
using SimpleApi.Application.Services.Interfaces;

namespace SimpleApi.API.Controllers;

[ApiController]
[Route("/api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAuthors(CancellationToken cancellationToken)
    {
        var authors = await _authorService.GetAllAuthorsAsync(cancellationToken);
        
        return Ok(authors);
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetAuthorById([FromRoute]int id, CancellationToken cancellationToken)
    {
        var author = await _authorService.GetAuthorByIdAsync(id, cancellationToken);
        
        return Ok(author);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAuthor([FromBody] AuthorDto author, CancellationToken cancellationToken)
    {
        var id = await _authorService.CreateAuthorAsync(author, cancellationToken);
        
        return Ok(id);
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> UpdateAuthor(
        [FromRoute] int id,
        [FromBody] AuthorDto author,
        CancellationToken cancellationToken)
    {
        author.Id = id;
        
        await _authorService.UpdateAuthorAsync(author, cancellationToken);
        
        return NoContent();
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> DeleteAuthor([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _authorService.DeleteAuthorAsync(id, cancellationToken);
        
        return NoContent();
    }
}
