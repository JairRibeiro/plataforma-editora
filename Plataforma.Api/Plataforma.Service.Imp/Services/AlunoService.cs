using Microsoft.EntityFrameworkCore;
using Plataforma.Entity.DTOs;
using Plataforma.Entity.Entities;
using Plataforma.Repository.IRepositories;
using Plataforma.Service.IServices;
using Plataforma.Shared.DTOs;

namespace Plataforma.Service.Imp.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio relacionada aos alunos
/// </summary>
/// <param name="alunoRepository">Repositório de alunos</param>
public class AlunoService(IAlunoRepository alunoRepository) : IAlunoService
{
    private readonly IAlunoRepository _alunoRepository = alunoRepository;
    private const int MinTermoBuscaLength = 2;
    private const int MaxResultadosBusca = 10;

    /// <summary>
    /// Obtém a lista de todos os alunos cadastrados no sistema
    /// </summary>
    /// <returns>Lista de DTOs com informações básicas dos alunos</returns>
    public async Task<List<AlunoDto>> ConsultarAlunos()
    {
        var alunos = await _alunoRepository.GetQueryable()
            .Include(a => a.Escola)
            .AsNoTracking()
            .OrderBy(a => a.Nome)
            .ToListAsync();

        return alunos.Select(MapearAlunoParaDto).ToList();
    }

    /// <summary>
    /// Obtém a lista paginada de todos os alunos cadastrados no sistema
    /// </summary>
    /// <param name="paginationParameters">Parâmetros de paginação</param>
    /// <returns>Resultado paginado com informações básicas dos alunos</returns>
    public async Task<PagedResult<AlunoDto>> ConsultarAlunosPaginado(PaginationParameters paginationParameters)
    {
        var query = _alunoRepository.GetQueryable()
            .Include(a => a.Escola)
            .AsNoTracking()
            .OrderBy(a => a.Nome);

        // Obter total de registros
        var totalCount = await query.CountAsync();

        // Aplicar paginação
        var alunos = await query
            .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
            .Take(paginationParameters.PageSize)
            .ToListAsync();

        var alunosDto = alunos.Select(MapearAlunoParaDto).ToList();

        return PagedResult<AlunoDto>.Create(
            alunosDto,
            totalCount,
            paginationParameters.PageNumber,
            paginationParameters.PageSize);
    }

    /// <summary>
    /// Busca alunos por nome (autocomplete)
    /// </summary>
    /// <param name="termo">Termo de busca</param>
    /// <returns>Lista de alunos que correspondem ao termo de busca (máximo 10)</returns>
    public async Task<List<AlunoDto>> BuscarPorNome(string termo)
    {
        if (string.IsNullOrWhiteSpace(termo) || termo.Length < MinTermoBuscaLength)
        {
            return new List<AlunoDto>();
        }

        var alunos = await _alunoRepository.GetQueryable()
            .Include(a => a.Escola)
            .Where(a => a.Nome.Contains(termo))
            .AsNoTracking()
            .OrderBy(a => a.Nome)
            .Take(MaxResultadosBusca)
            .ToListAsync();

        return alunos.Select(MapearAlunoParaDto).ToList();
    }

    /// <summary>
    /// Mapeia uma entidade Aluno para seu DTO correspondente
    /// </summary>
    /// <param name="aluno">Entidade Aluno</param>
    /// <returns>DTO do aluno</returns>
    private static AlunoDto MapearAlunoParaDto(Aluno aluno)
    {
        return new AlunoDto
        {
            Id = aluno.Id,
            Nome = aluno.Nome,
            CPF = aluno.CPF,
            Email = aluno.Email,
            Escola = aluno.Escola?.Nome ?? string.Empty
        };
    }
}
