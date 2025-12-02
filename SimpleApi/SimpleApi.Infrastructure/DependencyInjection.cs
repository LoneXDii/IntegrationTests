using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SimpleApi.Domain.Entities;
using SimpleApi.Domain.Interfaces;
using SimpleApi.Infrastructure.Database;
using SimpleApi.Infrastructure.Repositories;

namespace SimpleApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres");
        
        services.AddDbContext<IDbContext, AppDbContext>(opt => 
            opt.UseNpgsql(connectionString, opt => opt.EnableRetryOnFailure()));

        services
            .AddScoped<IRepository<Book>, BookRepository>()
            .AddScoped<IRepository<Author>, AuthorRepository>();
        
        return services;
    }
}
