using Microsoft.EntityFrameworkCore;
using SimpleApi.Domain.Entities;

namespace SimpleApi.Infrastructure.Database;

public interface IDbContext
{
    DbSet<Book> Books { get; set; }
    DbSet<Author> Authors { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    DbSet<T> Set<T>() where T : class;
    Task ApplyMigrationsAsync(CancellationToken cancellationToken = default);
}
