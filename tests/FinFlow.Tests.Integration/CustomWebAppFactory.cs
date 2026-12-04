using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace FinFlow.Tests.Integration;

/// <summary>
/// Sobe a aplicacao real (WebApplicationFactory&lt;Program&gt;) apontando o EF Core
/// para o PostgreSQL de teste. Exercita o pipeline completo: DI, seed,
/// migrations/EnsureCreated, controllers e views.
/// </summary>
public class CustomWebAppFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public CustomWebAppFactory(string connectionString) => _connectionString = connectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production"); // evita exceptions detalhadas; testa pipeline real
        // UseSetting chega antes de o Program ler a configuracao; ConfigureAppConfiguration chegaria tarde demais
        // (o teste antigo "com Oracle" rodava em memoria sem perceber por causa disso).
        builder.UseSetting("Database:Provider", "PostgreSQL");
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
        builder.UseSetting("Jobs:Enabled", "false");
        builder.UseSetting("Bank:WebhookToken", "token-de-teste-com-mais-de-24-caracteres");
        builder.UseSetting("Seed:DemoPassword", "Senha123!");
    }
}
