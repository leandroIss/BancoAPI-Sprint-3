using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(e =>
        {
            e.Property(u => u.Nome).HasMaxLength(100).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.SenhaHash).HasMaxLength(100).IsRequired();
            e.Property(u => u.Perfil).HasConversion<string>().HasMaxLength(20);

            // Nao permite apagar um usuario que ainda tem contas.
            e.HasMany(u => u.Contas)
             .WithOne(c => c.Usuario)
             .HasForeignKey(c => c.UsuarioId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Conta>(e =>
        {
            e.Property(c => c.Numero).HasMaxLength(20).IsRequired();
            e.HasIndex(c => c.Numero).IsUnique();
            e.Property(c => c.TipoConta).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Saldo).HasPrecision(18, 2);

            // Ao apagar a conta, o extrato dela tambem e apagado.
            e.HasMany(c => c.Transacoes)
             .WithOne(t => t.Conta)
             .HasForeignKey(t => t.ContaId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transacao>(e =>
        {
            e.Property(t => t.Tipo).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.Valor).HasPrecision(18, 2);
            e.Property(t => t.Taxa).HasPrecision(18, 2);
            e.Property(t => t.SaldoApos).HasPrecision(18, 2);
        });
    }
}
