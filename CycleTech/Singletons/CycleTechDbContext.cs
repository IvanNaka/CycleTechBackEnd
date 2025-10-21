using CycleTechAPI.Configurations;
using CycleTechAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Singletons;

public class CycleTechDbContext : DbContext
{
    public CycleTechDbContext(DbContextOptions<CycleTechDbContext> options)
        : base(options)
    {
    }

    public DbSet<Relatorio> Relatorios { get; set; }
    public DbSet<Coleta> Coletas { get; set; }
    public DbSet<Comunidade> Comunidades { get; set; }
    public DbSet<Material> Materiais { get; set; }
    public DbSet<PontoColeta> PontosColeta { get; set; }
    public DbSet<Administrador> Administradores { get; set; }
    public DbSet<Operador> Operadores { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<ColetaMaterial> ColetaMateriais { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IConfigurationScan).Assembly);
    }
}

