using Microsoft.EntityFrameworkCore;
using SimpleApi.Domain.Entities;

namespace SimpleApi.Infrastructure.Database;

internal class AppDbContext : DbContext, IDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) 
        : base(options) 
    { }  
    
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    
    public Task ApplyMigrationsAsync(CancellationToken cancellationToken = default)
    {
        return Database.MigrateAsync(cancellationToken);
    }
}
