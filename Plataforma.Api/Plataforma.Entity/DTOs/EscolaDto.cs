using Swashbuckle.AspNetCore.Annotations;

namespace Plataforma.Entity.DTOs;

/// <summary>
/// Dados básicos de uma escola
/// </summary>
public class EscolaDto
{
    /// <summary>
    /// ID único da escola
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("ID único da escola")]
    public int Id { get; set; }
    
    /// <summary>
    /// Nome da escola
    /// </summary>
    /// <example>Escola ABC</example>
    [SwaggerSchema("Nome da escola")]
    public string Nome { get; set; } = string.Empty;
    
    /// <summary>
    /// CNPJ da escola (somente números)
    /// </summary>
    /// <example>12345678000190</example>
    [SwaggerSchema("CNPJ da escola (14 dígitos)")]
    public string CNPJ { get; set; } = string.Empty;
    
    /// <summary>
    /// Endereço completo da escola
    /// </summary>
    /// <example>Rua A, 123</example>
    [SwaggerSchema("Endereço completo")]
    public string Endereco { get; set; } = string.Empty;
    
    /// <summary>
    /// Telefone de contato
    /// </summary>
    /// <example>11999998888</example>
    [SwaggerSchema("Telefone de contato")]
    public string Telefone { get; set; } = string.Empty;
    
    /// <summary>
    /// Data de cadastro da escola no sistema
    /// </summary>
    /// <example>2023-01-15T10:00:00</example>
    [SwaggerSchema("Data de cadastro")]
    public DateTime DataCadastro { get; set; }
}

/// <summary>
/// Dados completos de uma escola com resumo de mensalidades
/// </summary>
public class EscolaComMensalidadesDto
{
    /// <summary>
    /// ID único da escola
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("ID único da escola")]
    public int Id { get; set; }
    
    /// <summary>
    /// Nome da escola
    /// </summary>
    /// <example>Escola ABC</example>
    [SwaggerSchema("Nome da escola")]
    public string Nome { get; set; } = string.Empty;
    
    /// <summary>
    /// CNPJ da escola
    /// </summary>
    /// <example>12345678000190</example>
    [SwaggerSchema("CNPJ da escola")]
    public string CNPJ { get; set; } = string.Empty;
    
    /// <summary>
    /// Valor total já pago (soma de todas as parcelas pagas)
    /// </summary>
    /// <example>4500.00</example>
    [SwaggerSchema("Total pago em R$")]
    public decimal TotalPago { get; set; }
    
    /// <summary>
    /// Valor total pendente (soma de todas as parcelas pendentes e vencidas)
    /// </summary>
    /// <example>3150.00</example>
    [SwaggerSchema("Total pendente em R$")]
    public decimal TotalPendente { get; set; }
    
    /// <summary>
    /// Valor total geral (soma de todas as parcelas)
    /// </summary>
    /// <example>7650.00</example>
    [SwaggerSchema("Total geral em R$")]
    public decimal TotalGeral { get; set; }
    
    /// <summary>
    /// Quantidade de parcelas já pagas
    /// </summary>
    /// <example>10</example>
    [SwaggerSchema("Quantidade de parcelas pagas")]
    public int QuantidadeParcelasPagas { get; set; }
    
    /// <summary>
    /// Quantidade de parcelas pendentes ou vencidas
    /// </summary>
    /// <example>7</example>
    [SwaggerSchema("Quantidade de parcelas pendentes")]
    public int QuantidadeParcelasPendentes { get; set; }
    
    /// <summary>
    /// Lista de todas as parcelas de todos os alunos da escola
    /// </summary>
    [SwaggerSchema("Lista completa de parcelas")]
    public List<ParcelaDto> Parcelas { get; set; } = new();
}
