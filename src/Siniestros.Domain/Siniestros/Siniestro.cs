using Siniestros.Domain.Exceptions;
using Siniestros.Domain.Siniestros.Enums;
using Siniestros.Domain.Siniestros.ValueObjects;

namespace Siniestros.Domain.Siniestros;

public sealed class Siniestro
{
    public Guid Id { get; private set; }

    public FechaEvento FechaHoraEvento { get; private set; } = default!;
    public Ubicacion Ubicacion { get; private set; } = default!;

    public TipoSiniestro Tipo { get; private set; }

    public int VehiculosInvolucrados { get; private set; }
    public int NumeroVictimas { get; private set; }

    public string? Descripcion { get; private set; }

    // Constructor privado para forzar invariantes vía factory
    private Siniestro() { }

    private Siniestro(
        Guid id,
        FechaEvento fechaHoraEvento,
        Ubicacion ubicacion,
        TipoSiniestro tipo,
        int vehiculosInvolucrados,
        int numeroVictimas,
        string? descripcion)
    {
        if (id == Guid.Empty)
            throw new DomainException("El identificador del siniestro no puede ser vacío.");

        if (vehiculosInvolucrados < 0)
            throw new DomainException("El número de vehículos involucrados no puede ser negativo.");

        if (numeroVictimas < 0)
            throw new DomainException("El número de víctimas no puede ser negativo.");

        if (descripcion is not null && descripcion.Length > 500)
            throw new DomainException("La descripción no puede exceder 500 caracteres.");

        Id = id;
        FechaHoraEvento = fechaHoraEvento ?? throw new DomainException("La fecha y hora del evento es obligatoria.");
        Ubicacion = ubicacion ?? throw new DomainException("La ubicación es obligatoria.");
        Tipo = tipo;

        VehiculosInvolucrados = vehiculosInvolucrados;
        NumeroVictimas = numeroVictimas;
        Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
    }

    public static Siniestro Create(
        DateTime fechaHoraEvento,
        string departamento,
        string ciudad,
        TipoSiniestro tipo,
        int vehiculosInvolucrados,
        int numeroVictimas,
        string? descripcion = null,
        Guid? id = null)
    {
        var fecha = FechaEvento.From(fechaHoraEvento);
        var ubicacion = Ubicacion.From(departamento, ciudad);

        return new Siniestro(
            id ?? Guid.NewGuid(),
            fecha,
            ubicacion,
            tipo,
            vehiculosInvolucrados,
            numeroVictimas,
            descripcion);
    }
}

