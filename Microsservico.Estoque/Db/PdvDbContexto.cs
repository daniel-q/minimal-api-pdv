
using Microsoft.EntityFrameworkCore;
using Microsservico.Estoque.Dominio.Entidades;

namespace MinimalApiPdv.Infraestrutura.Db;

public class PdvDbContexto : DbContext
{
    public PdvDbContexto(DbContextOptions<PdvDbContexto> options) : base(options)
    {

    }
    public DbSet<Grupo> Grupos { get; set; }
    public DbSet<Produto> Produtos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>().Property(i => i.PrecoCompra).HasPrecision(18, 2);

        modelBuilder.Entity<Produto>().Property(i => i.PrecoVenda).HasPrecision(18, 2);

        modelBuilder.Entity<Produto>()
            .HasOne(p => p.Grupo)
            .WithMany(g => g.Produtos)
            .HasForeignKey(p => p.GrupoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed inicial opcional (útil para testes ou ambiente de dev)
        modelBuilder.Entity<Grupo>().HasData(
            new Grupo { Id = 1, Nome = "Eletrônicos" },
            new Grupo { Id = 2, Nome = "Alimentos" }
        );

        base.OnModelCreating(modelBuilder);
    }
}