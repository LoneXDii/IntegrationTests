using DotNet.Testcontainers.Builders;
using Testcontainers.PostgreSql;

namespace SimpleApi.IntegrationTests.TestInfrastructure;

public static class ContainersBuilder
{
    public static PostgreSqlContainer GetPostgreSqlContainer()
    {
        var databaseName = $"TestDatabase_{Guid.NewGuid():N}";
        var waitStrategy = Wait.ForUnixContainer()
            .UntilCommandIsCompleted($"psql -U postgres -d {databaseName} -c SELECT 1;");

        return new PostgreSqlBuilder()
            .WithImage("postgres:15.3")
            .WithPortBinding(5432, assignRandomHostPort: true)
            .WithHostname("db_for_integration_tests")
            .WithDatabase(databaseName)
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithWaitStrategy(waitStrategy)
            .WithTmpfsMount("/tmp")
            .WithAutoRemove(true)
            .Build();
    }
}
