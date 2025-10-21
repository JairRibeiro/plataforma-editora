using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace Plataforma.Shared.DTOs;

/// <summary>
/// Parâmetros de paginação para requisições
/// </summary>
public class PaginationParameters
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;

    /// <summary>
    /// Número da página (começa em 1)
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("Número da página (mínimo 1)")]
    [Range(1, int.MaxValue, ErrorMessage = "O número da página deve ser maior que zero")]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Quantidade de itens por página
    /// </summary>
    /// <example>10</example>
    [SwaggerSchema("Quantidade de itens por página (máximo 100)")]
    [Range(1, MaxPageSize, ErrorMessage = "O tamanho da página deve estar entre 1 e 100")]
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}
