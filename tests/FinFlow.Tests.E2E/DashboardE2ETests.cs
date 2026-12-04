using FluentAssertions;
using Microsoft.Playwright;

namespace FinFlow.Tests.E2E;

/// <summary>
/// Testes E2E (Playwright) que simulam um usuario real no navegador: entram pela tela de login e usam o sistema.
/// Requer a app rodando em Development (usuarios de demonstracao com a senha de estudo): defina E2E_BASE_URL
/// (ex: http://localhost:5080). Sem essa variavel o teste e ignorado, para nao quebrar o build local.
///
/// Setup do navegador (uma vez):  pwsh bin/Debug/net10.0/playwright.ps1 install chromium
/// </summary>
public class DashboardE2ETests
{
    private static string? BaseUrl => Environment.GetEnvironmentVariable("E2E_BASE_URL");

    private static async Task<IPage> EntrarAsync(IBrowser browser, string email = "admin@demo.com")
    {
        var page = await browser.NewPageAsync();
        await page.GotoAsync($"{BaseUrl}/Account/Login");
        await page.FillAsync("#Email", email);
        await page.FillAsync("#Senha", "Senha123!");
        await page.ClickAsync("button[type=submit]");
        await page.WaitForURLAsync("**/Dashboard**");
        return page;
    }

    [Fact]
    public async Task Dashboard_CarregaComSidebarEKpis()
    {
        if (string.IsNullOrWhiteSpace(BaseUrl)) return; // ignorado quando app nao esta no ar

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await EntrarAsync(browser);

        (await page.TitleAsync()).Should().Contain("Dashboard");
        (await page.Locator(".sidebar").CountAsync()).Should().Be(1);
        (await page.Locator(".kpi").CountAsync()).Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task ListaContas_MostraTabelaEFiltro()
    {
        if (string.IsNullOrWhiteSpace(BaseUrl)) return;

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await EntrarAsync(browser);

        await page.GotoAsync($"{BaseUrl}/Contas");

        (await page.Locator("table").CountAsync()).Should().BeGreaterThan(0);
        (await page.Locator("select[name=Status]").CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Auditor_NaoVeBotaoDeNovaConta()
    {
        if (string.IsNullOrWhiteSpace(BaseUrl)) return;

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await EntrarAsync(browser, "auditor@demo.com");

        (await page.Locator(".topbar__new").CountAsync()).Should().Be(0);
    }
}
