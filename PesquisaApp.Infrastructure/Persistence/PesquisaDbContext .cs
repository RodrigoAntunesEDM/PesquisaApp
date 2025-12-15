using Microsoft.EntityFrameworkCore;
using PesquisaApp.Domain.Entities;

namespace PesquisaApp.Infrastructure.Persistence;

public sealed class PesquisaDbContext : DbContext
{
    public DbSet<Pesquisa> Pesquisas => Set<Pesquisa>();

    public PesquisaDbContext(DbContextOptions<PesquisaDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PesquisaDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}