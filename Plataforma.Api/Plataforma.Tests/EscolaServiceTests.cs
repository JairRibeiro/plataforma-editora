using Moq;
using Plataforma.Entity.DTOs;
using Plataforma.Entity.Entities;
using Plataforma.Repository.IRepositories;
using Plataforma.Service.IServices;
using Plataforma.Service.Imp.Services;

namespace Plataforma.Tests;

public class EscolaServiceTests
{
    private readonly Mock<IEscolaRepository> _mockEscolaRepository;
    private readonly IEscolaService _escolaService;

    public EscolaServiceTests()
    {
        _mockEscolaRepository = new Mock<IEscolaRepository>();
        _escolaService = new EscolaService(_mockEscolaRepository.Object);
    }

    [Fact]
    public async Task ConsultarEscolas_ComEscolas_DeveRetornarListaOrdenada()
    {
        var escolas = new List<Escola>
        {
            new() { Id = 1, Nome = "Zebra", CNPJ = "111", Endereco = "A", Telefone = "111", DataCadastro = DateTime.Now },
            new() { Id = 2, Nome = "Alpha", CNPJ = "222", Endereco = "B", Telefone = "222", DataCadastro = DateTime.Now }
        };

        _mockEscolaRepository.Setup(r => r.ObterTodos(true)).ReturnsAsync(escolas);

        var resultado = await _escolaService.ConsultarEscolas();

        Assert.Equal(2, resultado.Count);
        Assert.Equal("Alpha", resultado[0].Nome);
    }

    [Fact]
    public async Task ConsultarMensalidadesPorEscola_ComIdInvalido_DeveLancarExcecao()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            async () => await _escolaService.ConsultarMensalidadesPorEscola(0));
    }

    [Fact]
    public async Task ConsultarMensalidadesPorEscola_ComEscolaNaoEncontrada_DeveLancarExcecao()
    {
        _mockEscolaRepository.Setup(r => r.ConsultarMensalidadesPorEscola(999)).ReturnsAsync((Escola?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _escolaService.ConsultarMensalidadesPorEscola(999));
    }

    [Fact]
    public async Task ConsultarMensalidadesPorEscola_ComDados_DeveCalcularCorretamente()
    {
        var aluno = new Aluno { Id = 1, Nome = "Joao", CPF = "111", Email = "a@a.com" };
        aluno.Parcelas = new List<Parcela>
        {
            new() { Id = 1, NumeroParcela = 1, Valor = 100m, Status = StatusParcela.Paga, DataPagamento = DateTime.Now, AlunoId = 1 },
            new() { Id = 2, NumeroParcela = 2, Valor = 100m, Status = StatusParcela.Pendente, AlunoId = 1 }
        };

        var escola = new Escola { Id = 1, Nome = "Escola", CNPJ = "111", Alunos = new List<Aluno> { aluno } };

        _mockEscolaRepository.Setup(r => r.ConsultarMensalidadesPorEscola(1)).ReturnsAsync(escola);

        var resultado = await _escolaService.ConsultarMensalidadesPorEscola(1);

        Assert.Equal(200m, resultado.TotalGeral);
        Assert.Equal(100m, resultado.TotalPago);
        Assert.Equal(100m, resultado.TotalPendente);
    }
}
