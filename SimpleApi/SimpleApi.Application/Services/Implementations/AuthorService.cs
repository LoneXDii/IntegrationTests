using SimpleApi.Application.Dto;
using SimpleApi.Application.Exceptions;
using SimpleApi.Application.Services.Interfaces;
using SimpleApi.Domain.Entities;
using SimpleApi.Domain.Interfaces;

namespace SimpleApi.Application.Services.Implementations;

internal class AuthorService : IAuthorService
{
    private readonly IRepository<Author> _repository;

    public AuthorService(IRepository<Author> repository)
    {
        _repository = repository;
    }

    public async Task<List<AuthorDto>> GetAllAuthorsAsync(CancellationToken cancellationToken)
    {
        var authors = await _repository.GetAllAsync(cancellationToken);

        return authors.Select(MapToAuthorDto).ToList();
    }

    public async Task<AuthorDto?> GetAuthorByIdAsync(int id, CancellationToken cancellationToken)
    {
        var author = await _repository.GetFirstAsync(x => x.Id == id, cancellationToken);

        if (author is null)
        {
            throw new NotFoundException("Requested author was not found");
        }
        
        return MapToAuthorDto(author);
    }

    public async Task<int> CreateAuthorAsync(AuthorDto authorDto, CancellationToken cancellationToken)
    {
        var author = new Author
        {
            FirstName = authorDto.FirstName,
            LastName = authorDto.LastName
        };
        
        var authorEntity = await _repository.AddAsync(author, cancellationToken);
        
        return authorEntity.Id;
    }

    public async Task UpdateAuthorAsync(AuthorDto authorDto, CancellationToken cancellationToken)
    {
        var isAuthorExist = await _repository.AnyAsync(a => a.Id == authorDto.Id, cancellationToken);

        if (!isAuthorExist)
        {
            throw new NotFoundException("Requested author was not found");
        }
        
        var author = new Author
        {
            Id = authorDto.Id,
            FirstName = authorDto.FirstName,
            LastName = authorDto.LastName
        };
        
        await _repository.UpdateAsync(author, cancellationToken);
    }

    public async Task DeleteAuthorAsync(int id, CancellationToken cancellationToken)
    {
        var author = await _repository.GetFirstAsync(a => a.Id == id, cancellationToken);

        if (author is not null)
        {
            await _repository.DeleteAsync(author, cancellationToken);
        }
    }

    private AuthorDto MapToAuthorDto(Author author)
    {
        return new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };
    }
}
