using ClientesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientesApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Pais> Paises => Set<Pais>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pais>().ToTable("Paises");
        modelBuilder.Entity<Cliente>().ToTable("Clientes");

        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.Pais)
            .WithMany(p => p.Clientes)
            .HasForeignKey(c => c.PaisId);
    }
}