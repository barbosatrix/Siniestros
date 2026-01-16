using Microsoft.EntityFrameworkCore;
using Siniestros.Domain.Siniestros;
using System.Collections.Generic;

namespace Siniestros.Application.Abstractions.Persistence;

public interface ISiniestrosReadDbContext
{
    DbSet<Siniestro> Siniestros { get; }
}
