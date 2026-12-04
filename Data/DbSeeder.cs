using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoApi.Data;

/// <summary>Cria o usuario administrador na primeira execucao.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IConfiguration config)
    {
        if (await context.Usuarios.AnyAsync(u => u.Perfil == Perfil.Admin))
            return;

        var secao = config.GetSection("AdminSeed");
        var admin = new Usuario
        {
            Nome = secao["Nome"] ?? "Administrador",
            Email = (secao["Email"] ?? "admin@banco.com").ToLowerInvariant(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(secao["Senha"] ?? "Admin@123"),
            Perfil = Perfil.Admin
        };

        context.Usuarios.Add(admin);
        await context.SaveChangesAsync();
    }
}
