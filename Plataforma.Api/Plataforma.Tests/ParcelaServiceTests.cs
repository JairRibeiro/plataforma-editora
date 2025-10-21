using Moq;
using Plataforma.Entity.DTOs;
using Plataforma.Entity.Entities;
using Plataforma.Repository.IRepositories;
using Plataforma.Service.IServices;
using Plataforma.Service.Imp.Services;
using System.ComponentModel.DataAnnotations;
using System.Threading;

namespace Plataforma.Tests;

/// <summary>
/// Testes unitários para ParcelaService - Cobertura 100%
/// </summary>
public class ParcelaServiceTests
{
    private readonly Mock<IParcelaRepository> _mockParcelaRepository;
    private readonly IParcelaService _parcelaService;

    public ParcelaServiceTests()
    {
        _mockParcelaRepository = new Mock<IParcelaRepository>();
        _parcelaService = new ParcelaService(_mockParcelaRepository.Object);
    }

    #region ConsultarParcelasPorAluno Tests

    [Fact]
    public async Task ConsultarParcelasPorAluno_ComAlunoValido_DeveRetornarParcelasDoAluno()
    {
        // Arrange
        var alunoId = 1;
        var aluno = CriarAluno(alunoId, "João Silva", "12345678901", "joao@email.com");
        var parcelas = new List<Parcela>
        {
            CriarParcela(1, 1, 450.00m, StatusParcela.Pendente, aluno),
            CriarParcela(2, 2, 450.00m, StatusParcela.Paga, aluno, DateTime.Now)
        };

        _mockParcelaRepository
            .Setup(repo => repo.ConsultarParcelasPorAluno(alunoId))
            .ReturnsAsync(parcelas);

        // Act
        var resultado = await _parcelaService.ConsultarParcelasPorAluno(alunoId);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(alunoId, resultado.Id);
        Assert.Equal("João Silva", resultado.Nome);
        Assert.Equal("12345678901", resultado.CPF);
        Assert.Equal("joao@email.com", resultado.Email);
        Assert.Equal(2, resultado.Parcelas.Count);
        Assert.Equal(900.00m, resultado.TotalGeral);
        Assert.Equal(450.00m, resultado.TotalPago);
        Assert.Equal(450.00m, resultado.TotalPendente);
        Assert.Equal(1, resultado.QuantidadeParcelasPagas);
        Assert.Equal(1, resultado.QuantidadeParcelasPendentes);
    }

    [Fact]
    public async Task ConsultarParcelasPorAluno_ComIdInvalido_DeveLancarArgumentException()
    {
        // Arrange
        var alunoId = 0;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            async () => await _parcelaService.ConsultarParcelasPorAluno(alunoId)
        );

        Assert.Equal("ID do aluno deve ser maior que zero (Parameter 'alunoId')", exception.Message);
        Assert.Equal("alunoId", exception.ParamName);
    }

    [Fact]
    public async Task ConsultarParcelasPorAluno_ComIdNegativo_DeveLancarArgumentException()
    {
        // Arrange
        var alunoId = -1;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            async () => await _parcelaService.ConsultarParcelasPorAluno(alunoId)
        );

        Assert.Equal("ID do aluno deve ser maior que zero (Parameter 'alunoId')", exception.Message);
    }

    [Fact]
    public async Task ConsultarParcelasPorAluno_ComListaVazia_DeveLancarInvalidOperationException()
    {
        // Arrange
        var alunoId = 99;
        _mockParcelaRepository
            .Setup(repo => repo.ConsultarParcelasPorAluno(alunoId))
            .ReturnsAsync(new List<Parcela>());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _parcelaService.ConsultarParcelasPorAluno(alunoId)
        );

        Assert.Equal($"Aluno com ID {alunoId} não foi encontrado ou não possui parcelas cadastradas", exception.Message);
    }

    [Fact]
    public async Task ConsultarParcelasPorAluno_ComListaNull_DeveLancarInvalidOperationException()
    {
        // Arrange
        var alunoId = 99;
        _mockParcelaRepository
            .Setup(repo => repo.ConsultarParcelasPorAluno(alunoId))
            .ReturnsAsync((List<Parcela>?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _parcelaService.ConsultarParcelasPorAluno(alunoId)
        );

        Assert.Contains("não foi encontrado", exception.Message);
    }

    [Fact]
    public async Task ConsultarParcelasPorAluno_ComMultiplasParcelasVencidas_DeveCalcularCorretamente()
    {
        // Arrange
        var alunoId = 1;
        var aluno = CriarAluno(alunoId, "Maria Santos", "98765432109", "maria@email.com");
        var parcelas = new List<Parcela>
        {
            CriarParcela(1, 1, 500.00m, StatusParcela.Paga, aluno, DateTime.Now.AddDays(-30)),
            CriarParcela(2, 2, 500.00m, StatusParcela.Vencida, aluno),
            CriarParcela(3, 3, 500.00m, StatusParcela.Pendente, aluno)
        };

        _mockParcelaRepository
            .Setup(repo => repo.ConsultarParcelasPorAluno(alunoId))
            .ReturnsAsync(parcelas);

        // Act
        var resultado = await _parcelaService.ConsultarParcelasPorAluno(alunoId);

        // Assert
        Assert.Equal(1500.00m, resultado.TotalGeral);
        Assert.Equal(500.00m, resultado.TotalPago);
        Assert.Equal(1000.00m, resultado.TotalPendente); // Vencida + Pendente
        Assert.Equal(1, resultado.QuantidadeParcelasPagas);
        Assert.Equal(2, resultado.QuantidadeParcelasPendentes);
    }

    #endregion

    #region PagarParcela Tests

    [Fact]
    public async Task PagarParcela_ComDadosValidos_DeveMarcarParcelaComoPaga()
    {
        // Arrange
        var parcelaId = 1;
        var aluno = CriarAluno(1, "João Silva", "12345678901", "joao@email.com");
        var parcela = CriarParcela(parcelaId, 1, 450.00m, StatusParcela.Pendente, aluno);
        
        var request = new MarcarParcelaPagaRequest
        {
            DataPagamento = new DateTime(2024, 1, 15, 14, 30, 0),
            Observacoes = "Pagamento via PIX"
        };

        _mockParcelaRepository
            .Setup(repo => repo.ObterParcela(parcelaId))
            .ReturnsAsync(parcela);

        _mockParcelaRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Parcela>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _parcelaService.PagarParcela(parcelaId, request);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(parcelaId, resultado.Id);
        Assert.Equal("Paga", resultado.Status);
        Assert.Equal(request.DataPagamento, resultado.DataPagamento);
        Assert.Equal("Pagamento via PIX", resultado.Observacoes);
        
        _mockParcelaRepository.Verify(repo => repo.UpdateAsync(It.Is<Parcela>(p => 
            p.Status == StatusParcela.Paga &&
            p.DataPagamento == request.DataPagamento &&
            p.Observacoes == "Pagamento via PIX"
        ), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PagarParcela_ComIdInvalido_DeveLancarArgumentException()
    {
        // Arrange
        var parcelaId = 0;
        var request = new MarcarParcelaPagaRequest { DataPagamento = DateTime.Now };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            async () => await _parcelaService.PagarParcela(parcelaId, request)
        );

        Assert.Equal("ID da parcela deve ser maior que zero (Parameter 'parcelaId')", exception.Message);
    }

    [Fact]
    public async Task PagarParcela_ComRequestNull_DeveLancarArgumentNullException()
    {
        // Arrange
        var parcelaId = 1;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            async () => await _parcelaService.PagarParcela(parcelaId, null!)
        );
    }

    [Fact]
    public async Task PagarParcela_ComObservacoesExcedendoLimite_DeveLancarValidationException()
    {
        // Arrange
        var parcelaId = 1;
        var request = new MarcarParcelaPagaRequest
        {
            DataPagamento = DateTime.Now,
            Observacoes = new string('A', 1001) // 1001 caracteres
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ValidationException>(
            async () => await _parcelaService.PagarParcela(parcelaId, request)
        );

        Assert.Equal("Observações não pode ter mais de 1000 caracteres", exception.Message);
    }

    [Fact]
    public async Task PagarParcela_ComParcelaNaoEncontrada_DeveLancarInvalidOperationException()
    {
        // Arrange
        var parcelaId = 999;
        var request = new MarcarParcelaPagaRequest { DataPagamento = DateTime.Now };

        _mockParcelaRepository
            .Setup(repo => repo.ObterParcela(parcelaId))
            .ReturnsAsync((Parcela?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _parcelaService.PagarParcela(parcelaId, request)
        );

        Assert.Equal($"Parcela com ID {parcelaId} não foi encontrada", exception.Message);
    }

    [Fact]
    public async Task PagarParcela_ComParcelaJaPaga_DeveLancarInvalidOperationException()
    {
        // Arrange
        var parcelaId = 1;
        var aluno = CriarAluno(1, "João Silva", "12345678901", "joao@email.com");
        var dataPagamentoOriginal = new DateTime(2024, 1, 10);
        var parcela = CriarParcela(parcelaId, 1, 450.00m, StatusParcela.Paga, aluno, dataPagamentoOriginal);
        
        var request = new MarcarParcelaPagaRequest { DataPagamento = DateTime.Now };

        _mockParcelaRepository
            .Setup(repo => repo.ObterParcela(parcelaId))
            .ReturnsAsync(parcela);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _parcelaService.PagarParcela(parcelaId, request)
        );

        Assert.Contains("já está marcada como paga em 10/01/2024", exception.Message);
    }

    [Fact]
    public async Task PagarParcela_ComParcelaJaPagaSemDataPagamento_DeveLancarInvalidOperationException()
    {
        // Arrange
        var parcelaId = 1;
        var aluno = CriarAluno(1, "João Silva", "12345678901", "joao@email.com");
        var parcela = CriarParcela(parcelaId, 1, 450.00m, StatusParcela.Paga, aluno);
        parcela.DataPagamento = null; // Cenário anômalo mas possível
        
        var request = new MarcarParcelaPagaRequest { DataPagamento = DateTime.Now };

        _mockParcelaRepository
            .Setup(repo => repo.ObterParcela(parcelaId))
            .ReturnsAsync(parcela);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _parcelaService.PagarParcela(parcelaId, request)
        );

        Assert.Contains("data desconhecida", exception.Message);
    }

    [Fact]
    public async Task PagarParcela_ComDataDefault_DeveUsarDataAtual()
    {
        // Arrange
        var parcelaId = 1;
        var aluno = CriarAluno(1, "João Silva", "12345678901", "joao@email.com");
        var parcela = CriarParcela(parcelaId, 1, 450.00m, StatusParcela.Pendente, aluno);
        
        var request = new MarcarParcelaPagaRequest
        {
            DataPagamento = default(DateTime) // Data inválida
        };

        _mockParcelaRepository
            .Setup(repo => repo.ObterParcela(parcelaId))
            .ReturnsAsync(parcela);

        _mockParcelaRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Parcela>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _parcelaService.PagarParcela(parcelaId, request);

        // Assert
        Assert.NotNull(resultado.DataPagamento);
        Assert.True((DateTime.Now - resultado.DataPagamento.Value).TotalSeconds < 5); // Deve ser próximo de agora
    }

    [Fact]
    public async Task PagarParcela_ComDataFutura_DeveUsarDataAtual()
    {
        // Arrange
        var parcelaId = 1;
        var aluno = CriarAluno(1, "João Silva", "12345678901", "joao@email.com");
        var parcela = CriarParcela(parcelaId, 1, 450.00m, StatusParcela.Pendente, aluno);
        
        var request = new MarcarParcelaPagaRequest
        {
            DataPagamento = DateTime.Now.AddDays(10) // Data futura
        };

        _mockParcelaRepository
            .Setup(repo => repo.ObterParcela(parcelaId))
            .ReturnsAsync(parcela);

        _mockParcelaRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Parcela>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _parcelaService.PagarParcela(parcelaId, request);

        // Assert
        Assert.NotNull(resultado.DataPagamento);
        Assert.True((DateTime.Now - resultado.DataPagamento.Value).TotalSeconds < 5);
    }

    [Fact]
    public async Task PagarParcela_ComObservacoesComEspacos_DeveAplicarTrim()
    {
        // Arrange
        var parcelaId = 1;
        var aluno = CriarAluno(1, "João Silva", "12345678901", "joao@email.com");
        var parcela = CriarParcela(parcelaId, 1, 450.00m, StatusParcela.Pendente, aluno);
        
        var request = new MarcarParcelaPagaRequest
        {
            DataPagamento = DateTime.Now,
            Observacoes = "  Pagamento via PIX  "
        };

        _mockParcelaRepository
            .Setup(repo => repo.ObterParcela(parcelaId))
            .ReturnsAsync(parcela);

        _mockParcelaRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Parcela>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _parcelaService.PagarParcela(parcelaId, request);

        // Assert
        Assert.Equal("Pagamento via PIX", resultado.Observacoes);
        
        _mockParcelaRepository.Verify(repo => repo.UpdateAsync(It.Is<Parcela>(p => 
            p.Observacoes == "Pagamento via PIX"
        ), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PagarParcela_ComObservacoesNull_NaoDeveLancarExcecao()
    {
        // Arrange
        var parcelaId = 1;
        var aluno = CriarAluno(1, "João Silva", "12345678901", "joao@email.com");
        var parcela = CriarParcela(parcelaId, 1, 450.00m, StatusParcela.Pendente, aluno);
        
        var request = new MarcarParcelaPagaRequest
        {
            DataPagamento = DateTime.Now,
            Observacoes = null
        };

        _mockParcelaRepository
            .Setup(repo => repo.ObterParcela(parcelaId))
            .ReturnsAsync(parcela);

        _mockParcelaRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Parcela>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _parcelaService.PagarParcela(parcelaId, request);

        // Assert
        Assert.Null(resultado.Observacoes);
    }

    #endregion

    #region Helper Methods

    private static Aluno CriarAluno(int id, string nome, string cpf, string email)
    {
        return new Aluno
        {
            Id = id,
            Nome = nome,
            CPF = cpf,
            Email = email,
            Telefone = "11999999999",
            DataNascimento = new DateTime(2000, 1, 1),
            DataMatricula = DateTime.Now.AddMonths(-10),
            EscolaId = 1
        };
    }

    private static Parcela CriarParcela(int id, int numero, decimal valor, StatusParcela status, Aluno aluno, DateTime? dataPagamento = null)
    {
        return new Parcela
        {
            Id = id,
            NumeroParcela = numero,
            Valor = valor,
            DataVencimento = DateTime.Now.AddMonths(numero),
            DataPagamento = dataPagamento,
            Status = status,
            AlunoId = aluno.Id,
            Aluno = aluno
        };
    }

    #endregion
}
