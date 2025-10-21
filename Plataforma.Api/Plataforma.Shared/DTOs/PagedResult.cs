using Swashbuckle.AspNetCore.Annotations;

namespace Plataforma.Shared.DTOs;

/// <summary>
/// Resultado paginado contendo dados e informações sobre a paginação
/// </summary>
/// <typeparam name="T">Tipo de dados paginados</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// Lista de itens da página atual
    /// </summary>
    [SwaggerSchema("Dados da página atual")]
    public List<T> Items { get; set; } = new();

    /// <summary>
    /// Número da página atual
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("Número da página atual")]
    public int PageNumber { get; set; }

    /// <summary>
    /// Quantidade de itens por página
    /// </summary>
    /// <example>10</example>
    [SwaggerSchema("Quantidade de itens por página")]
    public int PageSize { get; set; }

    /// <summary>
    /// Total de itens disponíveis
    /// </summary>
    /// <example>150</example>
    [SwaggerSchema("Total de itens")]
    public int TotalCount { get; set; }

    /// <summary>
    /// Total de páginas disponíveis
    /// </summary>
    /// <example>15</example>
    [SwaggerSchema("Total de páginas")]
    public int TotalPages { get; set; }

    /// <summary>
    /// Indica se existe uma página anterior
    /// </summary>
    /// <example>false</example>
    [SwaggerSchema("Indica se existe página anterior")]
    public bool HasPrevious => PageNumber > 1;

    /// <summary>
    /// Indica se existe uma próxima página
    /// </summary>
    /// <example>true</example>
    [SwaggerSchema("Indica se existe próxima página")]
    public bool HasNext => PageNumber < TotalPages;

    /// <summary>
    /// Cria um resultado paginado a partir de uma lista completa
    /// </summary>
    /// <param name="items">Lista de itens da página atual</param>
    /// <param name="totalCount">Total de itens</param>
    /// <param name="pageNumber">Número da página</param>
    /// <param name="pageSize">Tamanho da página</param>
    /// <returns>Resultado paginado</returns>
    public static PagedResult<T> Create(List<T> items, int totalCount, int pageNumber, int pageSize)
    {
        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }
}
