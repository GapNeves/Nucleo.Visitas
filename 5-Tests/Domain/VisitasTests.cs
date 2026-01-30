using Xunit;
using Nucleo.Visitas.Domain.Entities;
using Nucleo.Visitas.Domain.Enums;

namespace Nucleo.Visitas.Tests.Domain;

public class VisitaTests
{
    [Fact]
    public void Criar_ComDadosValidos_DeveFuncionar()
    {
        // Arrange & Act
        var visita = new Visita(1, 1, DateTime.UtcNow.AddDays(1), "Observação test");

        // Assert
        Assert.NotNull(visita);
        Assert.Equal(1, visita.ClienteId);
        Assert.Equal(1, visita.ImovelId);
        Assert.Equal(Status.StatusVisita.Agendada, visita.Status);
    }

    [Fact]
    public void Criar_ComDataNoPassado_DeveLancarExcecao()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => 
            new Visita(1, 1, DateTime.UtcNow.AddDays(-1), "Test"));
    }

    [Fact]
    public void Cancelar_ComMotivoValido_DeveAtualizarStatus()
    {
        // Arrange
        var visita = new Visita(1, 1, DateTime.UtcNow.AddDays(1), "Test");

        // Act
        visita.Cancelar("Cliente desistiu");

        // Assert
        Assert.Equal(Status.StatusVisita.Cancelada, visita.Status);
        Assert.Equal("Cliente desistiu", visita.MotivoCancelamento);
    }

    [Fact]
    public void Cancelar_SemMotivo_DeveLancarExcecao()
    {
        // Arrange
        var visita = new Visita(1, 1, DateTime.UtcNow.AddDays(1), "Test");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => visita.Cancelar(string.Empty));
    }

    [Fact]
    public void Cancelar_VisitaNaoCancelavel_DeveLancarExcecao()
    {
        // Arrange
        var visita = new Visita(1, 1, DateTime.UtcNow.AddDays(1), "Test");
        visita.Marcar(null, false);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => visita.Cancelar("Motivo"));
    }

    [Fact]
    public void Marcar_ComFeedbackValido_DeveAtualizarStatus()
    {
        // Arrange
        var visita = new Visita(1, 1, DateTime.UtcNow.AddDays(1), "Test");

        // Act
        visita.Marcar("Cliente satisfeito", true);

        // Assert
        Assert.Equal(Status.StatusVisita.Realizada, visita.Status);
        Assert.Equal("Cliente satisfeito", visita.FeedbackCliente);
        Assert.True(visita.FoiAlugado);
        Assert.NotNull(visita.DataRealizacao);
    }

    [Fact]
    public void Marcar_VisitaNaoAgendada_DeveLancarExcecao()
    {
        // Arrange
        var visita = new Visita(1, 1, DateTime.UtcNow.AddDays(1), "Test");
        visita.Cancelar("Teste");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => visita.Marcar(null, false));
    }

    [Fact]
    public void Marcar_VisitaJaRealizada_DeveLancarExcecao()
    {
        // Arrange
        var visita = new Visita(1, 1, DateTime.UtcNow.AddDays(1), "Test");
        visita.Marcar(null, false);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => visita.Marcar(null, false));
    }
}