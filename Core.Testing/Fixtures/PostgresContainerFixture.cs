using System.Threading.Tasks;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace Core.Testing.Fixtures;

public class PostgresContainerFixture: IAsyncLifetime
{
    private readonly PostgreSqlContainer container = new PostgreSqlBuilder("postgres:latest")
        .WithReuse(true)
        .Build();

    public NpgsqlDataSource DataSource { get; private set; } = default!;

    public async ValueTask InitializeAsync()
    {
        await container.StartAsync().ConfigureAwait(false);
        DataSource = new NpgsqlDataSourceBuilder(container.GetConnectionString()).Build();
    }

    public async ValueTask DisposeAsync()
    {
        await DataSource.DisposeAsync().ConfigureAwait(false);
        await container.StopAsync().ConfigureAwait(false);
    }
}
