using Siniestros.Domain.Siniestros;

namespace Siniestros.Application.Abstractions.Persistence;

public interface ISiniestroRepository
{
    Task AddAsync(Siniestro siniestro, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    // Task<PagedResult<Siniestro>> GetPagedAsync(
    //     string? departamento,
    //     DateTime? desde,
    //     DateTime? hasta,
    //     int pageNumber,
    //     int pageSize,
    //     CancellationToken cancellationToken);
}
