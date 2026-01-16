using MediatR;
using Microsoft.EntityFrameworkCore;
using Siniestros.Application.Abstractions.Messaging;
using Siniestros.Application.Abstractions.Persistence;
using Siniestros.Application.Siniestros.Dtos;
using Siniestros.Domain.Exceptions;

namespace Siniestros.Application.Siniestros.Queries.GetSiniestros;

public sealed class GetSiniestrosHandler : IRequestHandler<GetSiniestrosQuery, PagedResult<SiniestroDto>>
{
    private readonly ISiniestrosReadDbContext _db;

    public GetSiniestrosHandler(ISiniestrosReadDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<SiniestroDto>> Handle(GetSiniestrosQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize switch
        {
            < 1 => 10,
            > 100 => 100,
            _ => request.PageSize
        };

        if (request.From.HasValue && request.To.HasValue && request.From > request.To)
            throw new DomainException("El parámetro 'from' no puede ser mayor que 'to'.");

        var query = _db.Siniestros
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Departamento))
        {
            var dep = request.Departamento.Trim();
            query = query.Where(x => x.Ubicacion.Departamento == dep);
        }

        if (request.From.HasValue)
        {
            var from = request.From.Value;
            query = query.Where(x => x.FechaHoraEvento.Value >= from);
        }

        if (request.To.HasValue)
        {
            var to = request.To.Value;
            query = query.Where(x => x.FechaHoraEvento.Value <= to);
        }

        // Orden estable: más recientes primero
        query = query.OrderByDescending(x => x.FechaHoraEvento.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SiniestroDto(
                x.Id,
                x.FechaHoraEvento.Value,
                x.Ubicacion.Departamento,
                x.Ubicacion.Ciudad,
                x.Tipo,
                x.VehiculosInvolucrados,
                x.NumeroVictimas,
                x.Descripcion
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<SiniestroDto>(items, pageNumber, pageSize, totalCount);
    }
}
