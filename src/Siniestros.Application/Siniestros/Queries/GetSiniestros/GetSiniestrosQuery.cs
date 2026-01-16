using MediatR;
using Siniestros.Application.Abstractions.Messaging;
using Siniestros.Application.Siniestros.Dtos;

namespace Siniestros.Application.Siniestros.Queries.GetSiniestros;

public sealed record GetSiniestrosQuery(
    string? Departamento,
    DateTime? From,
    DateTime? To,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PagedResult<SiniestroDto>>;
