using Plataforma.Entity.DTOs;
using Plataforma.Entity.Entities;
using Plataforma.Repository.IRepositories;
using Plataforma.Service.IServices;
using Plataforma.Service.Imp.Helpers;
using Plataforma.Shared.DTOs;

namespace Plataforma.Service.Imp.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio relacionada às escolas
/// </summary>
/// <param name="escolaRepository">Repositório de escolas</param>
public class EscolaService(IEscolaRepository escolaRepository) : IEscolaService
{
    private readonly IEscolaRepository _escolaRepository = escolaRepository;

    /// <summary>
    /// Obtém a lista de todas as escolas cadastradas no sistema
    /// </summary>
    /// <returns>Lista de DTOs com informações básicas das escolas</returns>
    public async Task<List<EscolaDto>> ConsultarEscolas()
    {
        var escolas = await _escolaRepository.ObterTodos(asNoTracking: true);

        return escolas
            .OrderBy(e => e.Nome)
            .Select(MapearEscolaParaDto)
            .ToList();
    }

    /// <summary>
    /// Obtém a lista paginada de todas as escolas cadastradas no sistema
    /// </summary>
    /// <param name="paginationParameters">Parâmetros de paginação</param>
    /// <returns>Resultado paginado com informações básicas das escolas</returns>
    public async Task<PagedResult<EscolaDto>> ConsultarEscolasPaginado(PaginationParameters paginationParameters)
    {
        var todasEscolas = await _escolaRepository.ObterTodos(asNoTracking: true);
        
        var escolasOrdenadas = todasEscolas.OrderBy(e => e.Nome).ToList();
        var totalCount = escolasOrdenadas.Count;

        var escolasPaginadas = escolasOrdenadas
            .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
            .Take(paginationParameters.PageSize)
            .Select(MapearEscolaParaDto)
            .ToList();

        return PagedResult<EscolaDto>.Create(
            escolasPaginadas,
            totalCount,
            paginationParameters.PageNumber,
            paginationParameters.PageSize);
    }

    /// <summary>
    /// Obtém os detalhes de uma escola específica incluindo todas as suas mensalidades
    /// </summary>
    /// <param name="escolaId">ID da escola</param>
    /// <returns>
    /// DTO com informações da escola e resumo de mensalidades (pagas e pendentes)
    /// </returns>
    /// <exception cref="ArgumentException">Quando o ID da escola é inválido</exception>
    /// <exception cref="InvalidOperationException">Quando a escola não é encontrada</exception>
    public async Task<EscolaComMensalidadesDto> ConsultarMensalidadesPorEscola(int escolaId)
    {
        if (escolaId <= 0)
            throw new ArgumentException("ID da escola deve ser maior que zero", nameof(escolaId));

        var escola = await _escolaRepository.ConsultarMensalidadesPorEscola(escolaId)
            ?? throw new InvalidOperationException($"Escola com ID {escolaId} não foi encontrada");

        return ProcessarMensalidadesEscola(escola);
    }

    /// <summary>
    /// Processa as parcelas de uma escola em uma única iteração (otimização de performance)
    /// </summary>
    /// <param name="escola">Entidade Escola com alunos e parcelas carregadas</param>
    /// <returns>DTO com resumo financeiro completo</returns>
    private static EscolaComMensalidadesDto ProcessarMensalidadesEscola(Escola escola)
    {
        var parcelas = new List<ParcelaDto>();
        decimal totalPago = 0;
        decimal totalPendente = 0;
        int quantidadePagas = 0;

        var parcelasOrdenadas = escola.Alunos
            .SelectMany(a => a.Parcelas.Select(p => new { Parcela = p, Aluno = a }))
            .OrderBy(x => x.Aluno.Id)
            .ThenBy(x => x.Parcela.NumeroParcela);

        foreach (var item in parcelasOrdenadas)
        {
            var parcelaDto = MapearParcelaParaDto(item.Parcela, item.Aluno);
            parcelas.Add(parcelaDto);

            if (item.Parcela.Status == StatusParcela.Paga)
            {
                totalPago += item.Parcela.Valor;
                quantidadePagas++;
            }
            else
            {
                totalPendente += item.Parcela.Valor;
            }
        }

        return new EscolaComMensalidadesDto
        {
            Id = escola.Id,
            Nome = escola.Nome,
            CNPJ = escola.CNPJ,
            TotalPago = totalPago,
            TotalPendente = totalPendente,
            TotalGeral = totalPago + totalPendente,
            QuantidadeParcelasPagas = quantidadePagas,
            QuantidadeParcelasPendentes = parcelas.Count - quantidadePagas,
            Parcelas = parcelas
        };
    }

    /// <summary>
    /// Mapeia uma entidade Escola para seu DTO básico
    /// </summary>
    private static EscolaDto MapearEscolaParaDto(Escola escola)
    {
        return new EscolaDto
        {
            Id = escola.Id,
            Nome = escola.Nome,
            CNPJ = escola.CNPJ,
            Endereco = escola.Endereco,
            Telefone = escola.Telefone,
            DataCadastro = escola.DataCadastro
        };
    }

    /// <summary>
    /// Mapeia uma entidade Parcela para seu DTO correspondente
    /// </summary>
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
