namespace Plataforma.Entity.Entities;

public class Parcela : IEntity
{
    public int Id { get; set; }
    public int NumeroParcela { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public StatusParcela Status { get; set; }
    public string? Observacoes { get; set; }
    
    // Relacionamento com Aluno
    public int AlunoId { get; set; }
    public Aluno Aluno { get; set; } = null!;
}

public enum StatusParcela
{
    Pendente = 0,
    Paga = 1,
    Vencida = 2
}
