using Plataforma.Entity.DTOs;
using Plataforma.Shared.DTOs;

namespace Plataforma.Service.IServices;

/// <summary>
/// Interface de serviço para operações de negócio relacionadas a escolas
/// </summary>
public interface IEscolaService
{
    /// <summary>
    /// Obtém a lista de todas as escolas cadastradas no sistema
    /// </summary>
    /// <returns>Lista de DTOs com informações básicas das escolas ordenadas por nome</returns>
    Task<List<EscolaDto>> ConsultarEscolas();

    /// <summary>
    /// Obtém a lista paginada de todas as escolas cadastradas no sistema
    /// </summary>
    /// <param name="paginationParameters">Parâmetros de paginação</param>
    /// <returns>Resultado paginado com informações básicas das escolas ordenadas por nome</returns>
    Task<PagedResult<EscolaDto>> ConsultarEscolasPaginado(PaginationParameters paginationParameters);

    /// <summary>
    /// Obtém os detalhes de uma escola específica incluindo todas as suas mensalidades
    /// </summary>
    /// <param name="escolaId">ID da escola</param>
    /// <returns>DTO com informações da escola e resumo de mensalidades</returns>
    /// <exception cref="ArgumentException">Quando o ID da escola é inválido</exception>
    /// <exception cref="InvalidOperationException">Quando a escola não é encontrada</exception>
    Task<EscolaComMensalidadesDto> ConsultarMensalidadesPorEscola(int escolaId);
}
