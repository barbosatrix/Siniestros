using Microsoft.EntityFrameworkCore;
using Siniestros.Domain.Siniestros;

namespace Siniestros.Infrastructure.Persistence;

public sealed class SiniestrosDbContext : DbContext
{
    public SiniestrosDbContext(DbContextOptions<SiniestrosDbContext> options)
        : base(options)
    {
    }

    public DbSet<Siniestro> Siniestros => Set<Siniestro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SiniestrosDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}