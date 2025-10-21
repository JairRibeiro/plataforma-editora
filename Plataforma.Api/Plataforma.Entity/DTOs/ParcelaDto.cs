using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace Plataforma.Entity.DTOs;

/// <summary>
/// Dados de uma parcela de mensalidade
/// </summary>
public class ParcelaDto
{
    /// <summary>
    /// ID único da parcela
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("ID único da parcela")]
    public int Id { get; set; }
    
    /// <summary>
    /// Número sequencial da parcela
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("Número da parcela (1, 2, 3, etc.)")]
    public int NumeroParcela { get; set; }
    
    /// <summary>
    /// Valor da parcela em reais
    /// </summary>
    /// <example>450.00</example>
    [SwaggerSchema("Valor em R$")]
    public decimal Valor { get; set; }
    
    /// <summary>
    /// Data de vencimento da parcela
    /// </summary>
    /// <example>2024-09-10T00:00:00</example>
    [SwaggerSchema("Data de vencimento")]
    public DateTime DataVencimento { get; set; }
    
    /// <summary>
    /// Data em que o pagamento foi realizado (null se não pago)
    /// </summary>
    /// <example>2024-09-10T00:00:00</example>
    [SwaggerSchema("Data de pagamento (null se não pago)")]
    public DateTime? DataPagamento { get; set; }
    
    /// <summary>
    /// Status da parcela: Paga, Pendente ou Vencida
    /// </summary>
    /// <example>Paga</example>
    [SwaggerSchema("Status: Paga, Pendente ou Vencida")]
    public string Status { get; set; } = string.Empty;
    
    /// <summary>
    /// Observações sobre o pagamento (opcional)
    /// </summary>
    /// <example>Pagamento via PIX</example>
    [SwaggerSchema("Observações adicionais")]
    public string? Observacoes { get; set; }
    
    /// <summary>
    /// Nome do aluno associado a esta parcela
    /// </summary>
    /// <example>João Silva</example>
    [SwaggerSchema("Nome do aluno")]
    public string NomeAluno { get; set; } = string.Empty;
    
    /// <summary>
    /// ID do aluno associado a esta parcela
    /// </summary>
    /// <example>1</example>
    [SwaggerSchema("ID do aluno")]
    public int AlunoId { get; set; }
}

/// <summary>
/// Dados completos de um aluno com suas parcelas
/// </summary>
public class AlunoComParcelasDto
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
    /// Valor total já pago pelo aluno
    /// </summary>
    /// <example>2250.00</example>
    [SwaggerSchema("Total pago em R$")]
    public decimal TotalPago { get; set; }
    
    /// <summary>
    /// Valor total pendente (parcelas pendentes + vencidas)
    /// </summary>
    /// <example>3150.00</example>
    [SwaggerSchema("Total pendente em R$")]
    public decimal TotalPendente { get; set; }
    
    /// <summary>
    /// Valor total geral de todas as parcelas
    /// </summary>
    /// <example>5400.00</example>
    [SwaggerSchema("Total geral em R$")]
    public decimal TotalGeral { get; set; }
    
    /// <summary>
    /// Quantidade de parcelas já pagas
    /// </summary>
    /// <example>5</example>
    [SwaggerSchema("Quantidade de parcelas pagas")]
    public int QuantidadeParcelasPagas { get; set; }
    
    /// <summary>
    /// Quantidade de parcelas pendentes ou vencidas
    /// </summary>
    /// <example>7</example>
    [SwaggerSchema("Quantidade de parcelas pendentes")]
    public int QuantidadeParcelasPendentes { get; set; }
    
    /// <summary>
    /// Lista de todas as parcelas do aluno
    /// </summary>
    [SwaggerSchema("Lista completa de parcelas")]
    public List<ParcelaDto> Parcelas { get; set; } = new();
}

/// <summary>
/// Requisição para marcar uma parcela como paga
/// </summary>
public class MarcarParcelaPagaRequest
{
    /// <summary>
    /// Data em que o pagamento foi realizado
    /// </summary>
    /// <example>2024-01-15T14:30:00</example>
    [Required(ErrorMessage = "A data de pagamento é obrigatória")]
    [SwaggerSchema("Data de pagamento", Format = "date-time")]
    public DateTime DataPagamento { get; set; }
    
    /// <summary>
    /// Observações sobre o pagamento (forma de pagamento, comprovante, etc.)
    /// </summary>
    /// <example>Pagamento via PIX - Comprovante #123456</example>
    [SwaggerSchema("Observações adicionais (opcional)")]
    [MaxLength(1000, ErrorMessage = "Observações não pode ter mais de 1000 caracteres")]
    public string? Observacoes { get; set; }
}
