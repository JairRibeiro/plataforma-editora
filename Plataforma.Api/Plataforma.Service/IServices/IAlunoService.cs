using Plataforma.Entity.DTOs;
using Plataforma.Shared.DTOs;

namespace Plataforma.Service.IServices;

/// <summary>
/// Interface de serviço para operações de negócio relacionadas a alunos
/// </summary>
public interface IAlunoService
{
    /// <summary>
    /// Obtém a lista de todos os alunos cadastrados no sistema
    /// </summary>
    /// <returns>Lista de DTOs com informações básicas dos alunos ordenadas por nome</returns>
    Task<List<AlunoDto>> ConsultarAlunos();

    /// <summary>
    /// Obtém a lista paginada de todos os alunos cadastrados no sistema
    /// </summary>
    /// <param name="paginationParameters">Parâmetros de paginação</param>
    /// <returns>Resultado paginado com informações básicas dos alunos ordenadas por nome</returns>
    Task<PagedResult<AlunoDto>> ConsultarAlunosPaginado(PaginationParameters paginationParameters);

    /// <summary>
    /// Busca alunos por nome (funcionalidade de autocomplete)
    /// </summary>
    /// <param name="termo">Termo de busca (mínimo 2 caracteres)</param>
    /// <returns>Lista de até 10 alunos que correspondem ao termo de busca</returns>
    Task<List<AlunoDto>> BuscarPorNome(string termo);
}
