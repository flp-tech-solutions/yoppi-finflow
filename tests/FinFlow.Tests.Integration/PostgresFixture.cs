using Testcontainers.PostgreSql;

namespace FinFlow.Tests.Integration;

/// <summary>
/// Banco PostgreSQL real para os testes de integracao. Usa a variavel FINFLOW_TEST_PG (uma connection string de um
/// PostgreSQL ja rodando, com um banco descartavel) ou, sem ela, sobe um container efemero via Testcontainers.
/// Compartilhado por toda a colecao (sobe 1x).
/// </summary>
public class PostgresFixture : IAsyncLifetime
{
    private PostgreSqlContainer? _container;

    public string ConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        var external = Environment.GetEnvironmentVariable("FINFLOW_TEST_PG");
        if (!string.IsNullOrWhiteSpace(external))
        {
            ConnectionString = external;
            return;
        }
        _container = new PostgreSqlBuilder().WithImage("postgres:17-alpine").Build();
        await _container.StartAsync();
        ConnectionString = _container.GetConnectionString();
    }

    public async Task DisposeAsync()
    {
        if (_container is not null) await _container.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public class PostgresCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "postgres";
}
