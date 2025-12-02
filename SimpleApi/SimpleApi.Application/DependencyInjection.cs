using Microsoft.Extensions.DependencyInjection;
using SimpleApi.Application.Services.Implementations;
using SimpleApi.Application.Services.Interfaces;

namespace SimpleApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services
            .AddScoped<IBookService, BookService>()
            .AddScoped<IAuthorService, AuthorService>();
        
        return services;
    }
}
