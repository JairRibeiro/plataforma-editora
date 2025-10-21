using Swashbuckle.AspNetCore.Annotations;

namespace Plataforma.Shared.DTOs;

/// <summary>
/// Resposta padronizada da API
/// </summary>
/// <typeparam name="T">Tipo de dados retornado</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indica se a operação foi bem-sucedida
    /// </summary>
    /// <example>true</example>
    [SwaggerSchema("Indica sucesso ou falha da operação")]
    public bool Success { get; set; }
    
    /// <summary>
    /// Mensagem descritiva sobre o resultado da operação
    /// </summary>
    /// <example>Operação realizada com sucesso</example>
    [SwaggerSchema("Mensagem de retorno")]
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Dados retornados pela operação (null em caso de erro)
    /// </summary>
    [SwaggerSchema("Dados retornados")]
    public T? Data { get; set; }
    
    /// <summary>
    /// Lista de erros (vazio se não houver erros)
    /// </summary>
    /// <example>[]</example>
    [SwaggerSchema("Lista de erros")]
    public List<string> Errors { get; set; } = new();

    /// <summary>
    /// Cria uma resposta de sucesso
    /// </summary>
    /// <param name="data">Dados a serem retornados</param>
    /// <param name="message">Mensagem de sucesso</param>
    /// <returns>Resposta de sucesso</returns>
    public static ApiResponse<T> SuccessResponse(T data, string message = "Operação realizada com sucesso")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    /// <summary>
    /// Cria uma resposta de erro
    /// </summary>
    /// <param name="message">Mensagem de erro</param>
    /// <param name="errors">Lista de erros detalhados</param>
    /// <returns>Resposta de erro</returns>
    public static ApiResponse<T> ErrorResponse(string message, List<string>? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors ?? new List<string>()
        };
    }
}
