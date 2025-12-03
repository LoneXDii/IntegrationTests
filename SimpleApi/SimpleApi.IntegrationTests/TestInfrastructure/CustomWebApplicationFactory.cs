using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using SimpleApi.Infrastructure.Database;
using Testcontainers.PostgreSql;

namespace SimpleApi.IntegrationTests.TestInfrastructure;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer? _dbContainer;

    public CustomWebApplicationFactory()
    {
        _dbContainer = ContainersBuilder.GetPostgreSqlContainer();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((ctx, cfg) =>
        {
            var appSettings = new Dictionary<string, string>
            {
                {
                    "ConnectionStrings:Postgres", _dbContainer!.GetConnectionString()
                }
            };
            
            cfg.AddInMemoryCollection(appSettings!);
        });

        builder.UseTestServer()
            .ConfigureTestServices(services =>
            {
                var descriptor = services
                    .SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                
                if (descriptor is not null)
                {
                    services.Remove(descriptor);
                }
                
                var connectionString = _dbContainer!.GetConnectionString();
                services.AddDbContext<IDbContext, AppDbContext>(opt => 
                    opt.UseNpgsql(connectionString, opt => opt.EnableRetryOnFailure()));
            });
    }
    
    public async Task InitializeAsync()
    {
        if (_dbContainer is not null)
        {
            await _dbContainer.StartAsync();
            
            using var scope = Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IDbContext>();

            await dbContext.ApplyMigrationsAsync();
        }
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        if (_dbContainer is not null)
        {
            await _dbContainer.DisposeAsync();
        }
    }

    public override async ValueTask DisposeAsync()
    {
        if (_dbContainer is not null)
        {
            await _dbContainer.DisposeAsync();
        }

        await base.DisposeAsync();
    }
}
