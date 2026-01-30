using Xunit;
using Nucleo.Visitas.Domain.Entities;
using Nucleo.Visitas.Domain.Enums;

namespace Nucleo.Visitas.Tests.Domain;

public class ImovelTests
{
    [Fact]
    public void Criar_ComDadosValidos_DeveFuncionar()
    {
        // Arrange & Act
        var imovel = new Imovel("Apartamento 3 quartos", "Rua das Flores, 123", "São Paulo", 500000.00m);

        // Assert
        Assert.NotNull(imovel);
        Assert.Equal("Apartamento 3 quartos", imovel.Titulo);
        Assert.Equal("Rua das Flores, 123", imovel.Endereco);
        Assert.Equal("São Paulo", imovel.Cidade);
        Assert.Equal(500000.00m, imovel.Preco);
        Assert.Equal(Status.StatusImovel.Ativo, imovel.Status);
    }

    [Fact]
    public void PodeAgendarVisita_ImovelAtivo_RetornaTrue()
    {
        // Arrange
        var imovel = new Imovel("Apartamento", "Rua A", "São Paulo", 300000);

        // Act
        var resultado = imovel.PodeAgendarVisita();

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void PodeAgendarVisita_ImovelInativo_RetornaFalse()
    {
        // Arrange
        var imovel = new Imovel("Apartamento", "Rua A", "São Paulo", 300000);
        imovel.Desativar();

        // Act
        var resultado = imovel.PodeAgendarVisita();

        // Assert
        Assert.False(resultado);
    }

    [Fact]
    public void Desativar_MudaStatusParaInativo()
    {
        // Arrange
        var imovel = new Imovel("Apartamento", "Rua A", "São Paulo", 300000);

        // Act
        imovel.Desativar();

        // Assert
        Assert.Equal(Status.StatusImovel.Inativo, imovel.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    [InlineData(-1)]
    public void Criar_ComPrecoInvalido_DeveAceitar(decimal preco)
    {
        // Note: A validação de preço > 0 é feita no Validator, não na entidade
        // Mas é bom ter registrado que a entidade aceita qualquer preço
        var imovel = new Imovel("Apt", "Rua", "São Paulo", preco);
        Assert.NotNull(imovel);
    }
}
