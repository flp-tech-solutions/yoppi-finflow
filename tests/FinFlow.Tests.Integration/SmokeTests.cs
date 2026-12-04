using System.Net;
using FluentAssertions;

namespace FinFlow.Tests.Integration;

/// <summary>
/// Testes de integracao ponta-a-ponta sobre PostgreSQL real (Testcontainers ou FINFLOW_TEST_PG).
/// Sobe a app, roda o seed e bate nas rotas MVC + /health.
/// Requer Docker. No CI roda no runner ubuntu (Docker disponivel).
/// </summary>
[Collection(PostgresCollection.Name)]
public class SmokeTests
{
    private readonly PostgresFixture _db;
    public SmokeTests(PostgresFixture db) => _db = db;

    [Fact]
    public async Task Health_RetornaHealthy()
    {
        await using var factory = new CustomWebAppFactory(_db.ConnectionString);
        var client = factory.CreateClient();

        var resp = await client.GetAsync("/health");

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await resp.Content.ReadAsStringAsync()).Should().Be("Healthy");
    }

    [Theory]
    [InlineData("/Dashboard")]
    [InlineData("/Contas")]
    [InlineData("/Fornecedores")]
    [InlineData("/Relatorios")]
    public async Task Rotas_Principais_Retornam200(string url)
    {
        await using var factory = new CustomWebAppFactory(_db.ConnectionString);
        var client = factory.CreateClient();

        var resp = await client.GetAsync(url);

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
