using Microsoft.EntityFrameworkCore;
using SistemaBancario.API.Models;

namespace SistemaBancario.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Nome).HasMaxLength(120).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(30).IsRequired();
            entity.Property(u => u.Status).HasMaxLength(20).IsRequired().HasDefaultValue("Ativo");
            entity.Property(u => u.TokenVersion).HasDefaultValue(0);
        });

        modelBuilder.Entity<Conta>(entity =>
        {
            entity.HasIndex(c => c.NumeroConta).IsUnique();
            entity.Property(c => c.NumeroConta).HasMaxLength(20).IsRequired();
            entity.Property(c => c.Saldo).HasPrecision(18, 2);

            entity.HasOne(c => c.Usuario)
                  .WithMany(u => u.Contas)
                  .HasForeignKey(c => c.UsuarioId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Transacao>(entity =>
        {
            entity.Property(t => t.Valor).HasPrecision(18, 2);
            entity.Property(t => t.TaxaAplicada).HasPrecision(18, 2);
            entity.Property(t => t.Descricao).HasMaxLength(200);

            entity.HasOne(t => t.Conta)
                  .WithMany(c => c.Transacoes)
                  .HasForeignKey(t => t.ContaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
