using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Siniestros.Domain.Siniestros;
using Siniestros.Domain.Siniestros.Enums;

namespace Siniestros.Infrastructure.Persistence.Configurations;

public sealed class SiniestroConfiguration : IEntityTypeConfiguration<Siniestro>
{
    public void Configure(EntityTypeBuilder<Siniestro> builder)
    {
        builder.ToTable("Siniestros");

        builder.HasKey(x => x.Id);

        // Enum como int
        builder.Property(x => x.Tipo)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.VehiculosInvolucrados)
            .IsRequired();

        builder.Property(x => x.NumeroVictimas)
            .IsRequired();

        builder.Property(x => x.Descripcion)
            .HasMaxLength(500);

        builder.OwnsOne(x => x.FechaHoraEvento, owned =>
        {
            owned.Property(p => p.Value)
                .HasColumnName("FechaHoraEvento")
                .IsRequired();
        });

        builder.OwnsOne(x => x.Ubicacion, owned =>
        {
            owned.Property(p => p.Departamento)
                .HasColumnName("Departamento")
                .HasMaxLength(100)
                .IsRequired();

            owned.Property(p => p.Ciudad)
                .HasColumnName("Ciudad")
                .HasMaxLength(100)
                .IsRequired();
        });

        // Índices para consultas por filtros (departamento / rango fechas / combinación)
        builder.HasIndex("Departamento");
        builder.HasIndex("FechaHoraEvento");
        builder.HasIndex("Departamento", "FechaHoraEvento");
    }
}

