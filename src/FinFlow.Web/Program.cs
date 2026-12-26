using FinFlow.Configurations;
using FinFlow.Data;
using FinFlow.Infrastructure.Observability;
using FinFlow.Integrations.Banking;
using FinFlow.Repositories;
using FinFlow.Services;
using FinFlow.Services.Interfaces;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------------------------
// Serilog - logs estruturados (console + arquivo rotativo). CorrelationId vem
// do middleware. Em producao troque por sink central (Seq, Elastic, etc).
// ----------------------------------------------------------------------------
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} <{CorrelationId}>{NewLine}{Exception}")
    .WriteTo.File("logs/finflow-.log", rollingInterval: RollingInterval.Day,
        outputTemplate:
        "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} <{CorrelationId}>{NewLine}{Exception}"));

// ----------------------------------------------------------------------------
// Configuracao (Options pattern) - parametros financeiros vem do appsettings.
// ----------------------------------------------------------------------------
builder.Services.Configure<FinanceiroOptions>(
    builder.Configuration.GetSection(FinanceiroOptions.SectionName));

// ----------------------------------------------------------------------------
// Banco de dados - provider escolhido via "Database:Provider":
//   "PostgreSQL" -> padrao; o docker-compose sobe o banco junto (migrations versionadas)
//   "SqlServer"  -> SQL Server (schema criado direto, sem migrations)
//   "Oracle"     -> Oracle (schema criado direto, sem migrations)
//   "InMemory"   -> sem banco nenhum: para experimentar rapido; os dados somem ao reiniciar
// ----------------------------------------------------------------------------
var provider = (builder.Configuration["Database:Provider"] ?? "PostgreSQL").ToLowerInvariant();
var connectionString = builder.Configuration.GetConnectionString("Default");
if (provider != "inmemory" && string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        $"Defina ConnectionStrings:Default para o banco '{provider}' (ou use Database:Provider=InMemory). Veja o README.");

// Datas do dominio (vencimento, competencia) sao datas de calendario, sem fuso: grava como "timestamp" simples.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    switch (provider)
    {
        case "postgresql":
        case "postgres":
            options.UseNpgsql(connectionString);
            break;
        case "oracle":
            options.UseOracle(connectionString);
            break;
        case "sqlserver":
            options.UseSqlServer(connectionString);
            break;
        default:
            options.UseInMemoryDatabase("FinFlowDb");
            break;
    }
});

// ----------------------------------------------------------------------------
// Injecao de dependencia - Repository, Services e integracoes bancarias.
// ----------------------------------------------------------------------------
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();
builder.Services.AddScoped<IJurosMultaService, JurosMultaService>();
builder.Services.AddScoped<IFornecedorService, FornecedorService>();
builder.Services.AddScoped<ICadastroService, CadastroService>();
builder.Services.AddScoped<IContaPagarService, ContaPagarService>();
builder.Services.AddScoped<IAprovacaoService, AprovacaoService>();
builder.Services.AddScoped<IRegraAprovacaoService, RegraAprovacaoService>();
builder.Services.AddScoped<IPagamentoService, PagamentoService>();
builder.Services.AddScoped<IConciliacaoService, ConciliacaoService>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Contas a Receber (Fase 6)
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IContaReceberService, ContaReceberService>();

// Fluxo de Caixa (Fase 7)
builder.Services.AddScoped<IFluxoCaixaService, FluxoCaixaService>();

// Anexos (Fase 9) - storage local; troque por S3/MinIO implementando IFileStorage.
var uploadDir = builder.Configuration["Storage:LocalPath"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "uploads");
builder.Services.AddSingleton<FinFlow.Integrations.Storage.IFileStorage>(
    new FinFlow.Integrations.Storage.LocalFileStorage(uploadDir));
builder.Services.AddScoped<IAnexoService, AnexoService>();

// CNAB fake (Fase 5)
builder.Services.AddScoped<ICnabService, CnabService>();

// Notificações (Fase 12) - internas + canais fake (e-mail/WhatsApp)
builder.Services.AddScoped<FinFlow.Integrations.Notifications.INotificationChannel,
    FinFlow.Integrations.Notifications.FakeEmailChannel>();
builder.Services.AddScoped<FinFlow.Integrations.Notifications.INotificationChannel,
    FinFlow.Integrations.Notifications.FakeWhatsappChannel>();
builder.Services.AddScoped<INotificacaoService, NotificacaoService>();

// Compras (Fase 8)
builder.Services.AddScoped<ICompraService, CompraService>();

// Contabilidade (plano de contas + lançamentos)
builder.Services.AddScoped<IContabilidadeService, ContabilidadeService>();

// Chat interno (Módulo 24)
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddSignalR();

// Assistente RAG (Módulo 25) — providers FAKE/local (sem custo). Troque por OpenAI/Azure + Qdrant/pgvector (ver README).
builder.Services.AddSingleton<FinFlow.Integrations.Rag.IEmbeddingService, FinFlow.Integrations.Rag.FakeEmbeddingService>();
builder.Services.AddSingleton<FinFlow.Integrations.Rag.IVectorStore, FinFlow.Integrations.Rag.InMemoryVectorStore>();
builder.Services.AddSingleton<FinFlow.Integrations.Rag.ILlmProvider, FinFlow.Integrations.Rag.FakeLlmProvider>();
builder.Services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();
builder.Services.AddScoped<IPermissionAwareRetriever, PermissionAwareRetriever>();
builder.Services.AddScoped<IRagService, RagService>();

// Bancos fake: todos implementam IBankPaymentService; a factory escolhe pelo banco.
builder.Services.AddScoped<IBankPaymentService, GenericoPaymentServiceFake>();
builder.Services.AddScoped<IBankPaymentService, BancoBrasilPaymentServiceFake>();
builder.Services.AddScoped<IBankPaymentService, ItauPaymentServiceFake>();
builder.Services.AddScoped<IBankPaymentService, SantanderPaymentServiceFake>();
builder.Services.AddScoped<IBankPaymentServiceFactory, BankPaymentServiceFactory>();
builder.Services.AddScoped<IBankIntegrationService, BankIntegrationService>();

// ----------------------------------------------------------------------------
// Identity (autenticacao por cookie) + perfis (roles).
// ----------------------------------------------------------------------------
builder.Services
    .AddIdentity<FinFlow.Domain.Identity.AppUser, Microsoft.AspNetCore.Identity.IdentityRole>(options =>
    {
        // Senha com pelo menos 8 caracteres, maiuscula, numero e simbolo; 5 erros seguidos bloqueiam por 15 min.
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.AllowedForNewUsers = true;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddClaimsPrincipalFactory<FinFlow.Infrastructure.Tenancy.TenantClaimsFactory>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Cookie.Name = "finflow.auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    // Seguro sempre que a conexao for HTTPS (atras de proxy, via X-Forwarded-Proto); em http://localhost tambem funciona.
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});
builder.Services.AddAntiforgery(o =>
{
    o.Cookie.Name = "finflow.csrf";
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// Limite de tentativas por IP: login (contra forca bruta) e webhook bancario.
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("login", ctx => System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
        _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
    o.AddPolicy("webhook", ctx => System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
        _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions { PermitLimit = 60, Window = TimeSpan.FromMinutes(1) }));
});

// Segredos obrigatorios fora do ambiente de desenvolvimento: sem valor padrao no codigo.
var webhookToken = builder.Configuration["Bank:WebhookToken"];
if (!builder.Environment.IsDevelopment() && (string.IsNullOrWhiteSpace(webhookToken) || webhookToken.Length < 24))
    throw new InvalidOperationException(
        "Defina Bank:WebhookToken (variável Bank__WebhookToken) com pelo menos 24 caracteres aleatórios. Veja o .env.example.");

// Policies por perfil (usadas com [Authorize(Policy = ...)]).
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(FinFlow.Domain.Identity.Policies.PodeCadastrar, p => p.RequireRole(
        FinFlow.Domain.Identity.Roles.Admin, FinFlow.Domain.Identity.Roles.Financeiro))
    .AddPolicy(FinFlow.Domain.Identity.Policies.PodePagar, p => p.RequireRole(
        FinFlow.Domain.Identity.Roles.Admin, FinFlow.Domain.Identity.Roles.Financeiro))
    .AddPolicy(FinFlow.Domain.Identity.Policies.PodeAprovar, p => p.RequireRole(
        FinFlow.Domain.Identity.Roles.Admin, FinFlow.Domain.Identity.Roles.Gerente,
        FinFlow.Domain.Identity.Roles.Diretor))
    .AddPolicy(FinFlow.Domain.Identity.Policies.PodeVisualizar, p => p.RequireAuthenticatedUser())
    .AddPolicy(FinFlow.Domain.Identity.Policies.PodeAuditar, p => p.RequireRole(
        FinFlow.Domain.Identity.Roles.Admin, FinFlow.Domain.Identity.Roles.Diretor,
        FinFlow.Domain.Identity.Roles.Auditor))
    .AddPolicy(FinFlow.Domain.Identity.Policies.Administrar, p => p.RequireRole(
        FinFlow.Domain.Identity.Roles.Admin));

// Health checks: liveness simples + readiness do banco (quando relacional).
var healthChecks = builder.Services.AddHealthChecks();
if (provider != "inmemory")
    healthChecks.AddDbContextCheck<AppDbContext>("database");

// ----------------------------------------------------------------------------
// Jobs em background (Hangfire). Desligável via Jobs:Enabled (testes desligam).
// Storage em memória — para estudo. Em produção use SQL Server/PostgreSQL/Redis.
// ----------------------------------------------------------------------------
var jobsEnabled = builder.Configuration.GetValue("Jobs:Enabled", true);
if (jobsEnabled)
{
    builder.Services.AddHangfire(cfg => cfg
        .SetDataCompatibilityLevel(Hangfire.CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseInMemoryStorage());
    builder.Services.AddHangfireServer();
    builder.Services.AddScoped<FinFlow.Infrastructure.Jobs.JobsFinanceiros>();
}

// Todo POST/PUT/DELETE de formulario exige o token antiforgery (o webhook do banco declara a excecao).
builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
    FinFlow.Helpers.MensagensEmPortugues.Aplicar(o); // validacao em portugues
});

// API auxiliar + documentacao Swagger/OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new() { Title = "FinFlow API", Version = "v1",
        Description = "API REST auxiliar (read-only) do sistema de Contas a Pagar / Receber / Fluxo de Caixa." }));

var app = builder.Build();

// ----------------------------------------------------------------------------
// Inicializacao do banco + seed de dados de teste.
// ----------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (db.Database.IsNpgsql())
    {
        // PostgreSQL: migrations versionadas (src/FinFlow.Infrastructure/Data/Migrations).
        db.Database.Migrate();
    }
    else if (db.Database.IsRelational())
    {
        // Oracle / SQL Server: as migrations sao do PostgreSQL; cria o schema direto pelo modelo.
        db.Database.EnsureCreated();
    }
    else
    {
        db.Database.EnsureCreated(); // InMemory
    }

    await DataSeeder.SeedAsync(db);
    // Usuarios de demonstracao: em desenvolvimento usam a senha de estudo documentada no README; fora dele, so
    // sao criados se Seed:DemoPassword estiver definida (nenhuma senha fica fixa no codigo de producao).
    var demoPassword = app.Configuration["Seed:DemoPassword"];
    if (string.IsNullOrWhiteSpace(demoPassword) && app.Environment.IsDevelopment())
        demoPassword = IdentitySeeder.SenhaEstudo;
    if (string.IsNullOrWhiteSpace(demoPassword))
        app.Logger.LogWarning("Seed:DemoPassword não definida: usuários de demonstração não foram criados.");
    else
        await IdentitySeeder.SeedAsync(scope.ServiceProvider, demoPassword);

    // Indexa a base de conhecimento para o assistente RAG (vector store em memória).
    await scope.ServiceProvider.GetRequiredService<IDocumentIngestionService>().IngerirBaseAsync();
}

// ----------------------------------------------------------------------------
// Pipeline HTTP.
// ----------------------------------------------------------------------------

// Atrás de um proxy reverso (Coolify/Traefik, Nginx...) que termina o TLS:
// confia nos X-Forwarded-Proto/For para o app saber que a requisição é HTTPS.
if (!app.Environment.IsDevelopment())
{
    var fwd = new Microsoft.AspNetCore.Builder.ForwardedHeadersOptions
    {
        ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor
                         | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
    };
    fwd.KnownIPNetworks.Clear();
    fwd.KnownProxies.Clear();
    app.UseForwardedHeaders(fwd);

    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Swagger em /swagger: so em desenvolvimento, ou com Swagger:Enabled=true (nunca exposto por padrao).
if (app.Environment.IsDevelopment() || app.Configuration.GetValue("Swagger:Enabled", false))
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "FinFlow API v1"));
}

// Cabecalhos de seguranca em toda resposta.
app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";
    h["X-Frame-Options"] = "DENY";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
    h["Cross-Origin-Opener-Policy"] = "same-origin";
    if (!ctx.Request.Path.StartsWithSegments("/swagger") && !ctx.Request.Path.StartsWithSegments("/hangfire"))
        h["Content-Security-Policy"] =
            "default-src 'self'; " +
            "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; " +
            "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com; " +
            "font-src 'self' https://fonts.gstatic.com https://cdn.jsdelivr.net data:; " +
            "img-src 'self' data: blob:; connect-src 'self' ws: wss:; " +
            "frame-ancestors 'none'; base-uri 'self'; form-action 'self'; object-src 'none'";
    await next();
});

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging();   // 1 log resumido por request (metodo, rota, status, tempo)

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<FinFlow.Infrastructure.Tenancy.TenantMiddleware>(); // define empresa atual

// Endpoint de health (JSON simples). Pagina amigavel fica em /Status.
app.MapHealthChecks("/health").WithMetadata(new Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute());

// Painel e jobs recorrentes do Hangfire.
if (jobsEnabled)
{
    app.MapHangfireDashboard("/hangfire", new Hangfire.DashboardOptions
    {
        Authorization = new[] { new FinFlow.Infrastructure.Jobs.HangfireDashboardAuth() }
    });

    Hangfire.RecurringJob.AddOrUpdate<FinFlow.Infrastructure.Jobs.JobsFinanceiros>(
        "atualizar-vencidas", j => j.AtualizarVencidasAsync(), Hangfire.Cron.Hourly);
    Hangfire.RecurringJob.AddOrUpdate<FinFlow.Infrastructure.Jobs.JobsFinanceiros>(
        "alertas-vencimento", j => j.EnviarAlertasVencimentoAsync(), Hangfire.Cron.Daily);
    Hangfire.RecurringJob.AddOrUpdate<FinFlow.Infrastructure.Jobs.JobsFinanceiros>(
        "retry-transacoes-bancarias", j => j.ReprocessarTransacoesPendentesAsync(), Hangfire.Cron.Hourly);
}

app.MapControllers(); // controllers de API com rotas por atributo (api/v1/*)
app.MapHub<FinFlow.Hubs.ChatHub>("/chatHub"); // SignalR do chat interno

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();

// Expoe Program para testes de integracao (WebApplicationFactory<Program>).
public partial class Program
{
    /// <summary>Momento de inicializacao do processo (para exibir uptime em /Status).</summary>
    public static readonly DateTime StartedAtUtc = DateTime.UtcNow;
}
