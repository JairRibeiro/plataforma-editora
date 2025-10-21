using Plataforma.Entity.Entities;
using Plataforma.Service.Imp.Helpers;

namespace Plataforma.Tests;

public class StatusParcelaHelperTests
{
    [Theory]
    [InlineData(StatusParcela.Paga, "Paga")]
    [InlineData(StatusParcela.Pendente, "Pendente")]
    [InlineData(StatusParcela.Vencida, "Vencida")]
    public void ObterDescricao_ComStatusValido_DeveRetornarDescricaoCorreta(StatusParcela status, string descricaoEsperada)
    {
        var resultado = StatusParcelaHelper.ObterDescricao(status);
        
        Assert.Equal(descricaoEsperada, resultado);
    }

    [Fact]
    public void ObterDescricao_ComStatusInvalido_DeveRetornarDesconhecido()
    {
        var statusInvalido = (StatusParcela)999;
        
        var resultado = StatusParcelaHelper.ObterDescricao(statusInvalido);
        
        Assert.Equal("Desconhecido", resultado);
    }

    [Theory]
    [InlineData("Paga", true)]
    [InlineData("Pendente", false)]
    [InlineData("Vencida", false)]
    [InlineData("Desconhecido", false)]
    [InlineData("paga", false)] // Case sensitive
    [InlineData("", false)]
    public void IsPaga_ComDiferentesEntradas_DeveRetornarResultadoCorreto(string status, bool esperado)
    {
        var resultado = StatusParcelaHelper.IsPaga(status);
        
        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData("paga", StatusParcela.Paga)]
    [InlineData("Paga", StatusParcela.Paga)]
    [InlineData("PAGA", StatusParcela.Paga)]
    [InlineData("pendente", StatusParcela.Pendente)]
    [InlineData("vencida", StatusParcela.Vencida)]
    public void ObterEnum_ComDescricaoValida_DeveRetornarEnumCorreto(string descricao, StatusParcela esperado)
    {
        var resultado = StatusParcelaHelper.ObterEnum(descricao);
        
        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData("invalido")]
    [InlineData("")]
    public void ObterEnum_ComDescricaoInvalida_DeveLancarArgumentException(string descricaoInvalida)
    {
        Assert.Throws<ArgumentException>(() => StatusParcelaHelper.ObterEnum(descricaoInvalida));
    }

    [Fact]
    public void ObterEnum_ComDescricaoNull_DeveLancarArgumentException()
    {
        Assert.Throws<ArgumentException>(() => StatusParcelaHelper.ObterEnum(null!));
    }
}
