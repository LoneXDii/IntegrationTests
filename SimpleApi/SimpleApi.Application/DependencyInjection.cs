using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using SimpleApi.Application.Services.Implementations;
using SimpleApi.Application.Services.Interfaces;

namespace SimpleApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services
            .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly())
            .AddFluentValidationAutoValidation(cfg =>
            {
                cfg.EnableBodyBindingSourceAutomaticValidation = true;
            });
        
        services
            .AddScoped<IBookService, BookService>()
            .AddScoped<IAuthorService, AuthorService>();
        
        return services;
    }
}
