using Microsoft.EntityFrameworkCore;
using Siniestros.Application.Abstractions.Persistence;
using Siniestros.Application.Siniestros.Queries.GetSiniestros;
using Siniestros.Domain.Siniestros;
using Siniestros.Domain.Siniestros.Enums;
using Xunit;

namespace Siniestros.UnitTests.Application;

public sealed class GetSiniestrosHandlerTests
{
    [Fact]
    public async Task Handle_ShouldFilterByDepartamento_AndApplyPagination()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TestReadDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var db = new TestReadDbContext(options);

        // Datos: 3 en Cundinamarca, 2 en Antioquia
        var now = DateTime.UtcNow;

        db.Siniestros.AddRange(
            Siniestro.Create(now.AddDays(-1), "Cundinamarca", "Bogotá", TipoSiniestro.Colision, 2, 0, null),
            Siniestro.Create(now.AddDays(-2), "Cundinamarca", "Soacha", TipoSiniestro.Colision, 1, 1, "x"),
            Siniestro.Create(now.AddDays(-3), "Cundinamarca", "Chía", TipoSiniestro.Colision, 3, 0, null),
            Siniestro.Create(now.AddDays(-1), "Antioquia", "Medellín", TipoSiniestro.Colision, 2, 0, null),
            Siniestro.Create(now.AddDays(-2), "Antioquia", "Envigado", TipoSiniestro.Colision, 1, 0, null)
        );

        await db.SaveChangesAsync();

        var handler = new GetSiniestrosHandler(db);

        var query = new GetSiniestrosQuery(
            Departamento: "Cundinamarca",
            From: null,
            To: null,
            PageNumber: 1,
            PageSize: 2
        );

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(2, result.Items.Count);

        // Todos deben ser del departamento filtrado
        Assert.All(result.Items, i => Assert.Equal("Cundinamarca", i.Departamento));
    }


    [Fact]
    public async Task Handle_ShouldFilterByDateRange_Inclusive()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TestReadDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var db = new TestReadDbContext(options);

        var baseTime = new DateTime(2026, 01, 01, 12, 0, 0, DateTimeKind.Utc);

        // Fechas:
        // 2026-01-01 (IN)
        // 2026-01-05 (IN)
        // 2026-01-10 (OUT)
        db.Siniestros.AddRange(
            Siniestro.Create(baseTime.AddDays(0), "Cundinamarca", "Bogotá", TipoSiniestro.Colision, 2, 0, null),
            Siniestro.Create(baseTime.AddDays(4), "Cundinamarca", "Soacha", TipoSiniestro.Colision, 1, 0, null),
            Siniestro.Create(baseTime.AddDays(9), "Cundinamarca", "Chía", TipoSiniestro.Colision, 1, 0, null)
        );

        await db.SaveChangesAsync();

        var handler = new GetSiniestrosHandler(db);

        var from = baseTime.AddDays(0); 
        var to = baseTime.AddDays(4); 

        var query = new GetSiniestrosQuery(
            Departamento: null,
            From: from,
            To: to,
            PageNumber: 1,
            PageSize: 10
        );

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);

        // Verifica que TODOS estén dentro del rango (inclusive)
        Assert.All(result.Items, item =>
        {
            Assert.True(item.FechaHoraEvento >= from);
            Assert.True(item.FechaHoraEvento <= to);
        });
    }

    // DbContext de prueba solo para lectura
    private sealed class TestReadDbContext : DbContext, ISiniestrosReadDbContext
    {
        public TestReadDbContext(DbContextOptions<TestReadDbContext> options) : base(options) { }

        public DbSet<Siniestro> Siniestros => Set<Siniestro>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Siniestro>(builder =>
            {
                builder.HasKey(x => x.Id);

                builder.OwnsOne(x => x.FechaHoraEvento, owned =>
                {
                    owned.Property(p => p.Value).IsRequired();
                });

                builder.OwnsOne(x => x.Ubicacion, owned =>
                {
                    owned.Property(p => p.Departamento).IsRequired();
                    owned.Property(p => p.Ciudad).IsRequired();
                });
            });
        }
    }
}
