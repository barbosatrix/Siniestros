using MediatR;
using Siniestros.Domain.Siniestros.Enums;

namespace Siniestros.Application.Siniestros.Commands.CreateSiniestro;

public sealed record CreateSiniestroCommand(
    DateTime FechaHoraEvento,
    string Departamento,
    string Ciudad,
    TipoSiniestro Tipo,
    int VehiculosInvolucrados,
    int NumeroVictimas,
    string? Descripcion
) : IRequest<Guid>;
