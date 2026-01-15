using Siniestros.Domain.Exceptions;

namespace Siniestros.Domain.Siniestros.ValueObjects;

public sealed class FechaEvento
{
    public DateTime Value { get; private set; }

    private FechaEvento() { } // <- SOLO EF

    private FechaEvento(DateTime value)
    {
        if (value > DateTime.UtcNow)
            throw new DomainException("La fecha y hora del evento no puede ser futura.");

        Value = value;
    }

    public static FechaEvento From(DateTime value)
    {
        return new FechaEvento(value);
    }

    // Conversión implícita opcional (mejora ergonomía)
    public static implicit operator DateTime(FechaEvento fecha)
        => fecha.Value;

    public override string ToString() => Value.ToString("O");
}
