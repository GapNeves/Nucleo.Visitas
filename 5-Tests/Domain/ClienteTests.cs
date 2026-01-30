using Xunit;
using Nucleo.Visitas.Domain.Entities;

namespace Nucleo.Visitas.Tests.Domain;

public class ClienteTests
{
    [Fact]
    public void Criar_ComDadosValidos_DeveFuncionar()
    {
        // Arrange & Act
        var cliente = new Cliente("João Silva", "joao@email.com", "11999999999");

        // Assert
        Assert.NotNull(cliente);
        Assert.Equal("João Silva", cliente.Nome);
        Assert.Equal("joao@email.com", cliente.Email);
        Assert.Equal("11999999999", cliente.Telefone);
    }

    [Fact]
    public void Criar_ComNomeValido_DeveAceitar()
    {
        // Arrange & Act
        var cliente = new Cliente("João", "joao@email.com", "11999999999");

        // Assert
        Assert.Equal("João", cliente.Nome);
    }

    [Fact]
    public void AtualizarDados_ComDadosValidos_DeveAtualizarTodos()
    {
        // Arrange
        var cliente = new Cliente("João", "joao@email.com", "11999999999");

        // Act
        cliente.AtualizarDados("Maria Silva", "maria@email.com", "11988888888");

        // Assert
        Assert.Equal("Maria Silva", cliente.Nome);
        Assert.Equal("maria@email.com", cliente.Email);
        Assert.Equal("11988888888", cliente.Telefone);
    }
}