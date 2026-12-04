using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using FluentAssertions;

namespace FinFlow.Tests.Integration;

/// <summary>Protecoes de seguranca no app real (ambiente Production, PostgreSQL de verdade).</summary>
[Collection(PostgresCollection.Name)]
public class SecurityTests
{
    private const string WebhookToken = "token-de-teste-com-mais-de-24-caracteres";
    private readonly PostgresFixture _db;
    public SecurityTests(PostgresFixture db) => _db = db;

    [Fact]
    public async Task Respostas_TrazemCabecalhosDeSeguranca()
    {
        await using var factory = new CustomWebAppFactory(_db.ConnectionString);
        var resp = await factory.CreateClient().GetAsync("/Account/Login");

        resp.Headers.GetValues("X-Content-Type-Options").Should().Contain("nosniff");
        resp.Headers.GetValues("X-Frame-Options").Should().Contain("DENY");
        resp.Headers.GetValues("Content-Security-Policy").Single().Should().Contain("frame-ancestors 'none'");
        resp.Headers.Contains("Referrer-Policy").Should().BeTrue();
    }

    [Fact]
    public async Task Swagger_NaoFicaExpostoEmProducao()
    {
        await using var factory = new CustomWebAppFactory(_db.ConnectionString);
        var resp = await factory.CreateClient().GetAsync("/swagger/v1/swagger.json");
        resp.StatusCode.Should().NotBe(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("dev-token")]
    [InlineData("token-de-teste-com-mais-de-24-caracterez")]
    public async Task Webhook_SemTokenCerto_Recusa(string? token)
    {
        await using var factory = new CustomWebAppFactory(_db.ConnectionString);
        var client = factory.CreateClient();
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/bank/webhook")
        {
            Content = JsonContent.Create(new { codigoTransacao = "X1", status = 1 }),
        };
        if (token is not null) req.Headers.Add("X-Webhook-Token", token);

        (await client.SendAsync(req)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Webhook_ComTokenCerto_PassaDaAutenticacao()
    {
        await using var factory = new CustomWebAppFactory(_db.ConnectionString);
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/bank/webhook")
        {
            Content = JsonContent.Create(new { codigoTransacao = "NAO-EXISTE", status = 1 }),
        };
        req.Headers.Add("X-Webhook-Token", WebhookToken);

        // Transacao inexistente: 404, mas nunca 401 nem erro de antiforgery.
        (await factory.CreateClient().SendAsync(req)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Login_BloqueiaDepoisDeCincoErros()
    {
        await using var factory = new CustomWebAppFactory(_db.ConnectionString);
        var client = factory.CreateClient(new() { AllowAutoRedirect = false });

        async Task<string> Tentar(string senha)
        {
            var page = await client.GetStringAsync("/Account/Login");
            var token = Regex.Match(page, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Email"] = "auditor@demo.com", ["Senha"] = senha, ["__RequestVerificationToken"] = token,
            });
            var resp = await client.PostAsync("/Account/Login", form);
            return await resp.Content.ReadAsStringAsync();
        }

        for (var i = 0; i < 5; i++) await Tentar("senha-errada");
        // Mesmo com a senha certa, a conta fica bloqueada.
        var html = await Tentar("Senha123!");
        html.Should().Contain("Muitas tentativas erradas");
    }
}
