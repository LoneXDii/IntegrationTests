using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SimpleApi.Domain.Entities;
using SimpleApi.Domain.Interfaces;
using SimpleApi.Infrastructure.Database;

namespace SimpleApi.Infrastructure.Repositories;

public class BookRepository : IRepository<Book>
{
    private readonly IDbContext _dbContext;
    private readonly DbSet<Book> _dbSet;

    public BookRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<Book>();
    }
    
    public Task<List<Book>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _dbSet
            .Include(b => b.Author)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Book>> FilterAsync(Expression<Func<Book, bool>> predicate, CancellationToken cancellationToken)
    {
        return _dbSet.Where(predicate).ToListAsync(cancellationToken);
    }

    public Task<Book?> GetFirstAsync(Expression<Func<Book, bool>> predicate, CancellationToken cancellationToken)
    {
        return _dbSet
            .Include(b => b.Author)
            .FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<Book> AddAsync(Book entity, CancellationToken cancellationToken)
    {
        _dbSet.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return entity;
    }

    public async Task<Book> UpdateAsync(Book entity, CancellationToken cancellationToken)
    {
        _dbSet.Update(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return entity;
    }

    public Task DeleteAsync(Book entity, CancellationToken cancellationToken)
    {
        _dbSet.Remove(entity);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> AnyAsync(Expression<Func<Book, bool>> predicate, CancellationToken cancellationToken)
    {
        return _dbSet.AnyAsync(predicate, cancellationToken);
    }
}
