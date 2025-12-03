using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SimpleApi.Domain.Entities;
using SimpleApi.Domain.Interfaces;
using SimpleApi.Infrastructure.Database;

namespace SimpleApi.Infrastructure.Repositories;

public class AuthorRepository: IRepository<Author>
{
    private readonly IDbContext _dbContext;
    private readonly DbSet<Author> _dbSet;

    public AuthorRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<Author>();
    }
    
    public Task<List<Author>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _dbSet.ToListAsync(cancellationToken);
    }

    public Task<List<Author>> FilterAsync(Expression<Func<Author, bool>> predicate, CancellationToken cancellationToken)
    {
        return _dbSet.Where(predicate).ToListAsync(cancellationToken);
    }

    public Task<Author?> GetFirstAsync(Expression<Func<Author, bool>> predicate, CancellationToken cancellationToken)
    {
        return _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<Author> AddAsync(Author entity, CancellationToken cancellationToken)
    {
        _dbSet.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return entity;
    }

    public async Task<Author> UpdateAsync(Author entity, CancellationToken cancellationToken)
    {
        _dbSet.Update(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return entity;
    }

    public Task DeleteAsync(Author entity, CancellationToken cancellationToken)
    {
        _dbSet.Remove(entity);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> AnyAsync(Expression<Func<Author, bool>> predicate, CancellationToken cancellationToken)
    {
        return _dbSet.AnyAsync(predicate, cancellationToken);
    }
}
