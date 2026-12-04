using FinFlow.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace FinFlow.Data;

/// <summary>
/// Cria roles e usuarios de teste (um por perfil). Idempotente.
/// A senha vem de Seed:DemoPassword; em desenvolvimento, sem configuracao, usa a senha de estudo do README.
/// </summary>
public static class IdentitySeeder
{
    /// <summary>Senha de estudo, usada so no ambiente de desenvolvimento local.</summary>
    public const string SenhaEstudo = "Senha123!";

    private static readonly (string email, string nome, string role)[] Usuarios =
    {
        ("admin@demo.com",      "Administrador",   Roles.Admin),
        ("financeiro@demo.com", "Ana Financeiro",  Roles.Financeiro),
        ("gerente@demo.com",    "Bruno Gerente",   Roles.Gerente),
        ("diretor@demo.com",    "Carla Diretora",  Roles.Diretor),
        ("auditor@demo.com",    "Diego Auditor",   Roles.Auditor),
    };

    public static async Task SeedAsync(IServiceProvider sp, string senha)
    {
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();

        foreach (var role in Roles.Todos)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        foreach (var (email, nome, role) in Usuarios)
        {
            if (await userManager.FindByEmailAsync(email) is not null) continue;

            var user = new AppUser { UserName = email, Email = email, NomeCompleto = nome, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, senha);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, role);
        }
    }
}
