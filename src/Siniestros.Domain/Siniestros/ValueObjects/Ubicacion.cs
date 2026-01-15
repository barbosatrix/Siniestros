using Siniestros.Domain.Exceptions;

namespace Siniestros.Domain.Siniestros.ValueObjects;

public sealed class Ubicacion
{
    public string Departamento { get; } = default!;
    public string Ciudad { get; } = default!;

    private Ubicacion() { } // <- SOLO EF

    private Ubicacion(string departamento, string ciudad)
    {
        if (string.IsNullOrWhiteSpace(departamento))
            throw new DomainException("El departamento es obligatorio.");

        if (string.IsNullOrWhiteSpace(ciudad))
            throw new DomainException("La ciudad es obligatoria.");

        Departamento = departamento.Trim();
        Ciudad = ciudad.Trim();
    }

    public static Ubicacion From(string departamento, string ciudad)
    {
        return new Ubicacion(departamento, ciudad);
    }

    public override string ToString()
        => $"{Ciudad}, {Departamento}";
}

