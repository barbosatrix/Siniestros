using MediatR;
using Microsoft.AspNetCore.Mvc;
using Siniestros.Api.Contracts.Siniestros;
using Siniestros.Application.Siniestros.Commands.CreateSiniestro;

namespace Siniestros.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SiniestrosController : ControllerBase
{
    private readonly IMediator _mediator;

    public SiniestrosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registra un siniestro vial.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CreateSiniestroResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateSiniestroRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateSiniestroCommand(
            FechaHoraEvento: request.FechaHoraEvento,
            Departamento: request.Departamento,
            Ciudad: request.Ciudad,
            Tipo: request.Tipo,
            VehiculosInvolucrados: request.VehiculosInvolucrados,
            NumeroVictimas: request.NumeroVictimas,
            Descripcion: request.Descripcion
        );

        var id = await _mediator.Send(command, cancellationToken);

        // Devuelve 201 + Location + body
        return CreatedAtAction(
            actionName: nameof(GetByIdPlaceholder),
            routeValues: new { id },
            value: new CreateSiniestroResponse(id)
        );
    }

    // Placeholder para que CreatedAtAction tenga un endpoint de referencia.
    // Más adelante sera reemplazarlo por un GetById real o eliminar CreatedAtAction.
    [HttpGet("{id:guid}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult GetByIdPlaceholder(Guid id) => Ok();
}
