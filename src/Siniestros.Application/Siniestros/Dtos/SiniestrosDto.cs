using Siniestros.Domain.Siniestros.Enums;

namespace Siniestros.Application.Siniestros.Dtos;

public sealed record SiniestroDto(
    Guid Id,
    DateTime FechaHoraEvento,
    string Departamento,
    string Ciudad,
    TipoSiniestro Tipo,
    int VehiculosInvolucrados,
    int NumeroVictimas,
    string? Descripcion
);