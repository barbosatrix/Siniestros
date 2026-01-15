using Siniestros.Domain.Siniestros.Enums;

namespace Siniestros.Api.Contracts.Siniestros;

public sealed record CreateSiniestroRequest(
    DateTime FechaHoraEvento,
    string Departamento,
    string Ciudad,
    TipoSiniestro Tipo,
    int VehiculosInvolucrados,
    int NumeroVictimas,
    string? Descripcion
);