using MediatR;
using Siniestros.Application.Abstractions.Persistence;
using Siniestros.Domain.Exceptions;
using Siniestros.Domain.Siniestros;

namespace Siniestros.Application.Siniestros.Commands.CreateSiniestro;

public sealed class CreateSiniestroHandler : IRequestHandler<CreateSiniestroCommand, Guid>
{
    private readonly ISiniestroRepository _repository;

    public CreateSiniestroHandler(ISiniestroRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateSiniestroCommand request, CancellationToken cancellationToken)
    {
        #region Validaciones de entrada (Future-FluentApi)
        if (string.IsNullOrWhiteSpace(request.Departamento))
            throw new DomainException("El departamento es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Ciudad))
            throw new DomainException("La ciudad es obligatoria.");

        if (request.FechaHoraEvento > DateTime.UtcNow)
            throw new DomainException("La fecha no puede ser mayor a la actual.");

        #endregion

        var siniestro = Siniestro.Create(
            fechaHoraEvento: request.FechaHoraEvento,
            departamento: request.Departamento,
            ciudad: request.Ciudad,
            tipo: request.Tipo,
            vehiculosInvolucrados: request.VehiculosInvolucrados,
            numeroVictimas: request.NumeroVictimas,
            descripcion: request.Descripcion
        );

        await _repository.AddAsync(siniestro, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return siniestro.Id;
    }
}
