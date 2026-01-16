using Moq;
using Siniestros.Application.Abstractions.Persistence;
using Siniestros.Application.Siniestros.Commands.CreateSiniestro;
using Siniestros.Domain.Siniestros;
using Siniestros.Domain.Siniestros.Enums;
using Xunit;

namespace Siniestros.UnitTests.Application;

public sealed class CreateSiniestroHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPersistSiniestro_AndReturnId()
    {
        // Arrange
        var repo = new Mock<ISiniestroRepository>();

        // Capturamos el siniestro que se intenta guardar
        Siniestro? captured = null;

        repo.Setup(r => r.AddAsync(It.IsAny<Siniestro>(), It.IsAny<CancellationToken>()))
            .Callback<Siniestro, CancellationToken>((s, _) => captured = s)
            .Returns(Task.CompletedTask);

        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new CreateSiniestroHandler(repo.Object);

        var command = new CreateSiniestroCommand(
            FechaHoraEvento: DateTime.UtcNow.AddMinutes(-10),
            Departamento: "Cundinamarca",
            Ciudad: "Bogotá",
            Tipo: TipoSiniestro.Colision, // ajusta al enum real
            VehiculosInvolucrados: 2,
            NumeroVictimas: 0,
            Descripcion: "Test"
        );

        // Act
        var id = await handler.Handle(command, CancellationToken.None);

        // Assert
        repo.Verify(r => r.AddAsync(It.IsAny<Siniestro>(), It.IsAny<CancellationToken>()), Times.Once);
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        Assert.NotEqual(Guid.Empty, id);
        Assert.NotNull(captured);
        Assert.Equal(id, captured!.Id);
    }
}
