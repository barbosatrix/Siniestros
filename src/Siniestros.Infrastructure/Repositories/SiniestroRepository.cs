using Siniestros.Application.Abstractions.Persistence;
using Siniestros.Domain.Siniestros;
using Siniestros.Infrastructure.Persistence;

namespace Siniestros.Infrastructure.Repositories;

public sealed class SiniestroRepository : ISiniestroRepository
{
    private readonly SiniestrosDbContext _dbContext;

    public SiniestroRepository(SiniestrosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Siniestro siniestro, CancellationToken cancellationToken)
    {
        await _dbContext.Siniestros.AddAsync(siniestro, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}

