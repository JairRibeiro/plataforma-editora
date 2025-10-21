using Swashbuckle.AspNetCore.Annotations;

namespace Plataforma.Entity.DTOs;

/// <summary>
/// Dados básicos de um aluno
/// </summary>
public class AlunoDto
{
    /// <summary>
    /// ID único do aluno
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("ID único do aluno")]
    public int Id { get; set; }
    
    /// <summary>
    /// Nome completo do aluno
    /// </summary>
    /// <example>João Silva</example>
    [SwaggerSchema("Nome completo do aluno")]
    public string Nome { get; set; } = string.Empty;
    
    /// <summary>
    /// CPF do aluno (somente números)
    /// </summary>
    /// <example>12345678901</example>
    [SwaggerSchema("CPF do aluno (11 dígitos)")]
    public string CPF { get; set; } = string.Empty;
    
    /// <summary>
    /// Email de contato do aluno
    /// </summary>
    /// <example>joao@email.com</example>
    [SwaggerSchema("Email de contato")]
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Nome da escola onde o aluno está matriculado
    /// </summary>
    /// <example>Escola ABC</example>
    [SwaggerSchema("Nome da escola")]
    public string Escola { get; set; } = string.Empty;
}
