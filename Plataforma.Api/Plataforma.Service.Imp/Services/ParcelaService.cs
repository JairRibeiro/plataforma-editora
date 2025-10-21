using Plataforma.Entity.DTOs;
using Plataforma.Entity.Entities;
using Plataforma.Repository.IRepositories;
using Plataforma.Service.IServices;
using Plataforma.Service.Imp.Helpers;
using System.ComponentModel.DataAnnotations;

namespace Plataforma.Service.Imp.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio relacionada às parcelas
/// </summary>
/// <param name="parcelaRepository">Repositório de parcelas</param>
public class ParcelaService(IParcelaRepository parcelaRepository) : IParcelaService
{
    private readonly IParcelaRepository _parcelaRepository = parcelaRepository;
    private const int MaxObservacoesLength = 1000;

    /// <summary>
    /// Obtém todas as parcelas de um aluno específico com resumo financeiro
    /// </summary>
    /// <param name="alunoId">ID do aluno</param>
    /// <returns>
    /// DTO com informações do aluno e suas parcelas (pagas e pendentes)
    /// </returns>
    /// <exception cref="ArgumentException">Quando alunoId é inválido</exception>
    /// <exception cref="InvalidOperationException">Quando o aluno não é encontrado</exception>
    public async Task<AlunoComParcelasDto> ConsultarParcelasPorAluno(int alunoId)
    {
        if (alunoId <= 0)
            throw new ArgumentException("ID do aluno deve ser maior que zero", nameof(alunoId));

        var parcelas = await _parcelaRepository.ConsultarParcelasPorAluno(alunoId);

        if (parcelas == null || parcelas.Count == 0)
            throw new InvalidOperationException($"Aluno com ID {alunoId} não foi encontrado ou não possui parcelas cadastradas");

        var aluno = parcelas[0].Aluno;

        return ProcessarParcelasAluno(parcelas, aluno);
    }

    /// <summary>
    /// Marca uma parcela como paga, registrando a data de pagamento e observações
    /// </summary>
    /// <param name="parcelaId">ID da parcela a ser marcada como paga</param>
    /// <param name="request">Dados do pagamento (data e observações opcionais)</param>
    /// <returns>
    /// DTO contendo a parcela atualizada em caso de sucesso
    /// </returns>
    /// <exception cref="ArgumentException">Quando parcelaId é inválido ou request é null</exception>
    /// <exception cref="InvalidOperationException">Quando a parcela não existe ou já está paga</exception>
    /// <exception cref="ValidationException">Quando as observações excedem o tamanho máximo</exception>
    public async Task<ParcelaDto> PagarParcela(int parcelaId, MarcarParcelaPagaRequest request)
    {
        // Validações
        if (parcelaId <= 0)
            throw new ArgumentException("ID da parcela deve ser maior que zero", nameof(parcelaId));

        ArgumentNullException.ThrowIfNull(request);

        if (!string.IsNullOrWhiteSpace(request.Observacoes) && request.Observacoes.Length > MaxObservacoesLength)
            throw new ValidationException($"Observações não pode ter mais de {MaxObservacoesLength} caracteres");

        var parcela = await _parcelaRepository.ObterParcela(parcelaId)
            ?? throw new InvalidOperationException($"Parcela com ID {parcelaId} não foi encontrada");

        // Verificar se já está paga
        if (parcela.Status == StatusParcela.Paga)
        {
            var dataPagamentoFormatada = parcela.DataPagamento.HasValue
                ? parcela.DataPagamento.Value.ToString("dd/MM/yyyy")
                : "data desconhecida";

            throw new InvalidOperationException(
                $"Parcela {parcelaId} já está marcada como paga em {dataPagamentoFormatada}");
        }

        // Validar e normalizar data de pagamento
        var dataPagamento = NormalizarDataPagamento(request.DataPagamento);

        // Atualizar parcela
        parcela.DataPagamento = dataPagamento;
        parcela.Observacoes = request.Observacoes?.Trim();
        parcela.Status = StatusParcela.Paga;

        // Persistir alterações
        await _parcelaRepository.UpdateAsync(parcela);

        return MapearParcelaParaDto(parcela, parcela.Aluno);
    }

    /// <summary>
    /// Processa as parcelas de um aluno em uma única iteração (otimização de performance)
    /// </summary>
    /// <param name="parcelas">Lista de parcelas do aluno</param>
    /// <param name="aluno">Entidade Aluno</param>
    /// <returns>DTO com resumo financeiro completo</returns>
    private static AlunoComParcelasDto ProcessarParcelasAluno(List<Parcela> parcelas, Aluno aluno)
    {
        var parcelasDto = new List<ParcelaDto>(parcelas.Count);
        decimal totalPago = 0;
        decimal totalPendente = 0;
        int quantidadePagas = 0;

        foreach (var parcela in parcelas)
        {
            var parcelaDto = MapearParcelaParaDto(parcela, aluno);
            parcelasDto.Add(parcelaDto);

            if (parcela.Status == StatusParcela.Paga)
            {
                totalPago += parcela.Valor;
                quantidadePagas++;
            }
            else
            {
                totalPendente += parcela.Valor;
            }
        }

        return new AlunoComParcelasDto
        {
            Id = aluno.Id,
            Nome = aluno.Nome,
            CPF = aluno.CPF,
            Email = aluno.Email,
            TotalPago = totalPago,
            TotalPendente = totalPendente,
            TotalGeral = totalPago + totalPendente,
            QuantidadeParcelasPagas = quantidadePagas,
            QuantidadeParcelasPendentes = parcelas.Count - quantidadePagas,
            Parcelas = parcelasDto
        };
    }

    /// <summary>
    /// Normaliza a data de pagamento, garantindo que seja válida e não futura
    /// </summary>
    /// <param name="dataPagamento">Data informada pelo usuário</param>
    /// <returns>Data normalizada</returns>
    private static DateTime NormalizarDataPagamento(DateTime dataPagamento)
    {
        // Se data inválida ou futura, usar data atual
        if (dataPagamento == default || dataPagamento > DateTime.Now)
        {
            return DateTime.Now;
        }

        return dataPagamento;
    }

    /// <summary>
    /// Mapeia uma entidade Parcela para seu DTO correspondente
    /// </summary>
    /// <param name="parcela">Entidade Parcela</param>
    /// <param name="aluno">Entidade Aluno relacionada</param>
    /// <returns>DTO da parcela</returns>
    private static ParcelaDto MapearParcelaParaDto(Parcela parcela, Aluno aluno)
    {
        return new ParcelaDto
        {
            Id = parcela.Id,
            NumeroParcela = parcela.NumeroParcela,
            Valor = parcela.Valor,
            DataVencimento = parcela.DataVencimento,
            DataPagamento = parcela.DataPagamento,
            Status = StatusParcelaHelper.ObterDescricao(parcela.Status),
            Observacoes = parcela.Observacoes,
            NomeAluno = aluno.Nome,
            AlunoId = aluno.Id
        };
    }
}
