using Siniestros.Domain.Exceptions;
using Siniestros.Domain.Siniestros.ValueObjects;
using Xunit;

namespace Siniestros.UnitTests.Domain;

public sealed class FechaEventoTests
{
    [Fact]
    public void From_ShouldThrowDomainException_WhenDateIsInTheFuture()
    {
        // Arrange
        var future = DateTime.UtcNow.AddMinutes(5);

        // Act
        var act = () => FechaEvento.From(future);

        // Assert
        Assert.Throws<DomainException>(act);
    }
}
